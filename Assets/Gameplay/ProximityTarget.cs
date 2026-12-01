using UnityEngine;

public static class ProximityTarget
{
    public static MarketVendor Nearest(Transform player, MarketVendor[] vendors,float range)
    {
        MarketVendor best=null;
        Vector3 origin=player.position+Vector3.up*1.65f;
        foreach(var vendor in vendors)
        {
            if(!vendor || !vendor.isActiveAndEnabled) continue;
            Vector3 offset=vendor.transform.position+Vector3.up*1.65f-origin;
            float distance=offset.magnitude;
            if(distance>range) continue;
            if(Physics.Raycast(origin,offset.normalized,out var hit,distance,~0,QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(vendor.transform)) continue;
            range=distance; best=vendor;
        }
        return best;
    }
}
