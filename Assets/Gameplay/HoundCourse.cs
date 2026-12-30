using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// One small navigation surface owned by the active MainWorld journey.
// Use physical geometry so that both bridges, the summit and chalet steps agree with the player.
internal sealed class HoundCourse : System.IDisposable
{
    readonly NavMeshData data;
    NavMeshDataInstance instance;
    readonly NavMeshPath path=new();
    readonly List<NavMeshObstacle> gates=new();
    readonly Vector3[] corners=new Vector3[64];
    int next,count;
    Vector3 destination;
    float refresh;

    public HoundCourse()
    {
        var bounds=new Bounds(new Vector3(0,6,104),new Vector3(110,24,248));
        var sources=new List<NavMeshBuildSource>(1500);
        NavMeshBuilder.CollectSources(bounds,~0,NavMeshCollectGeometry.PhysicsColliders,0,
            new List<NavMeshBuildMarkup>(),sources);
        // Dynamic barriers must route the dog around locked paths and release the path when opened.
        for(int i=sources.Count-1;i>=0;i--)
        {
            var c=sources[i].component;
            if(!c) continue;
            if(c is CharacterController || c.name is "Blizzard bank" or "Winter sentry") { sources.RemoveAt(i); continue; }
            if(c is not BoxCollider box || c.name is not ("West leaf" or "East leaf" or "Three seals"
                or "Swarm" or "Snow keeper" or "Archive hatch" or "Pass shutter" or "Enchanted hedge")) continue;
            sources.RemoveAt(i);
            var barrier=box.gameObject.AddComponent<NavMeshObstacle>();
            barrier.shape=NavMeshObstacleShape.Box;
            barrier.center=box.center;
            barrier.size=box.size;
            barrier.carving=true;
            barrier.carveOnlyStationary=false;
            gates.Add(barrier);
        }
        var cfg=NavMesh.GetSettingsByIndex(0);
        cfg.agentHeight=1.05f;
        cfg.agentRadius=.29f;
        cfg.agentClimb=.32f;
        cfg.agentSlope=45;
        cfg.minRegionArea=1;
        cfg.overrideVoxelSize=true;
        cfg.voxelSize=.12f;
        data=NavMeshBuilder.BuildNavMeshData(cfg,sources,bounds,Vector3.zero,Quaternion.identity);
        instance=NavMesh.AddNavMeshData(data);
    }

    public void Dispose()
    {
        foreach(var gate in gates) if(gate) Object.Destroy(gate);
        if(instance.valid) instance.Remove();
        if(data) Object.Destroy(data);
    }

    public void Reset() { next=count=0; refresh=0; }

    public static bool Project(Vector3 from,out Vector3 position)
    {
        bool ok=NavMesh.SamplePosition(from,out var sample,2,NavMesh.AllAreas);
        position=sample.position;
        return ok;
    }

    // Consume a distance budget along the path. Never snap to a moved player or cut across the ravine.
    public Vector3 Advance(Vector3 start,Vector3 goal,float speed,float dt,Transform player)
    {
        refresh-=dt;
        if(!Project(start,out var origin) || !Project(goal,out var end)) return start;
        if(refresh<=0 || (end-destination).sqrMagnitude>.8f || (next>=count && (end-origin).sqrMagnitude>.01f))
        {
            destination=end;
            refresh=.22f;
            next=0;
            count=NavMesh.CalculatePath(origin,end,NavMesh.AllAreas,path) ? path.GetCornersNonAlloc(corners) : 0;
        }
        var point=origin;
        float budget=speed*dt;
        while(next<count && budget>.0001f)
        {
            var step=Vector3.MoveTowards(point,corners[next],budget);
            var delta=step-point;
            float length=delta.magnitude;
            if(length>.0001f && Physics.SphereCast(point+Vector3.up*.62f,.155f,delta/length,
                out var hit,length,~0,QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(player)
                && hit.collider.TryGetComponent<NavMeshObstacle>(out _))
            {
                Reset();
                break;
            }
            point=step;
            budget-=length;
            if((point-corners[next]).sqrMagnitude<.00001f) next++;
            else break;
        }
        // Remove the navmesh voxel offset and follow the actual slope under the paws.
        if(Physics.Raycast(point+Vector3.up*.84f,Vector3.down,out var floor,1.36f,~0,QueryTriggerInteraction.Ignore)
            && !floor.transform.IsChildOf(player) && floor.normal.y>.65f)
            point.y=floor.point.y+.025f;
        return Vector3.MoveTowards(start,point,speed*dt);
    }
}
