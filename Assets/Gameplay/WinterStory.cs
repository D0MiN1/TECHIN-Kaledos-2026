// The box, the journal and the victory sequence share the same letter and translation.
// The workshop photo is available before the reveal and deliberately omits the confession.
public static class WinterStory
{
    public const int Pages = 4;
    public const string LetterEvent = "warden.letter";
    public const string LetterLt = "„Mielas Kalėdų Seneli, šiemet man nereikia jokios dovanos. Noriu tik vėl ateiti į dirbtuves ir padėti tau. Tu esi mano vienintelis draugas.\n\n– G.“";
    public const string LetterEn = "“Dear Santa, I don’t need a present this year. I just want to come back to the workshop and help you. You’re my only friend.\n\n– G.”";

    public readonly struct Spread
    {
        public readonly int picture;
        public readonly string title, body, closing;
        public Spread(int picture, string title, string body, string closing="")
        {
            this.picture=picture;
            this.title=title;
            this.body=body;
            this.closing=closing;
        }
    }

    public static Spread Photograph(bool en) => en
        ? new Spread(0,"The old photograph",
            "Fifty years ago. A young Santa and a little green boy are decorating a tree together in the workshop. Both are reaching for the same star.",
            "The clock keeps time again. Take the photograph to the cave.")
        : new Spread(0,"Sena nuotrauka",
            "Prieš 50 metų. Jaunas Kalėdų Senelis ir mažas žalias berniukas kartu puošia eglutę dirbtuvėse. Abu tiesia rankas prie tos pačios žvaigždės.",
            "Laikrodis vėl eina teisingai. Nunešk nuotrauką į olą.");

    public static Spread Chapter(int index,bool en)
    {
        switch(index)
        {
            case 0:
                return en
                    ? new Spread(0,"Santa’s secret",
                        "In the cave, beside the twelfth shard, lay a dusty old box. A photograph showed a young Santa and a little green boy decorating a tree. Beneath it lay a folded letter in a child’s uneven handwriting.", LetterEn)
                    : new Spread(0,"Kalėdų Senelio paslaptis",
                        "Prie dvyliktosios šukės Grinčo oloje gulėjo sena, apdulkėjusi dėžutė. Nuotraukoje jaunas Kalėdų Senelis ir mažas žalias berniukas kartu puošė eglutę. Po ja – sulankstytas laiškas, parašytas kreivomis vaikiškomis raidėmis.", LetterLt);
            case 1:
                return en
                    ? new Spread(1,"The unopened letter",
                        "Santa was quiet for a long time. At last he spoke.\n\nFifty years ago, the Grinch used to visit the workshop every winter. He was green and angular, with sharp claws. Some elves feared him and complained that he frightened the children.\n\nThat Christmas Eve, to keep the peace, Santa told him never to come back. In the rush, he mixed up his lists and sent him a lump of coal instead of a present.")
                    : new Spread(1,"Neatplėštas laiškas",
                        "Kalėdų Senelis ilgai tylėjo, o paskui pagaliau prabilo.\n\nPrieš 50 metų Grinčas kiekvieną žiemą ateidavo į dirbtuves. Jis buvo kitoks – žalias, kampuotas, su aštriais nagais. Kai kurie elfai jo bijojo ir skundėsi, kad jis gąsdina vaikus.\n\nTą Kūčių vakarą Kalėdų Senelis, nenorėdamas pykčio dirbtuvėse, pasakė Grinčui daugiau nebeateiti. O vietoj dovanos, skubėdamas ir susipainiojęs sąrašuose, atsiuntė jam anglį.");
            case 2:
                return en
                    ? new Spread(2,"The climb",
                        "Santa never opened the Grinch’s letter. He found it years later, but he was too ashamed to go and say he was sorry.\n\nThe Grinch hadn’t destroyed the star. Just once, he wanted someone to come and visit him, the way he used to visit them.",
                        "Santa climbed the Ice Mountain himself. He apologised and invited the Grinch to put the last shard in place.")
                    : new Spread(2,"Kelias į Ledinį kalną",
                        "Grinčo laiško jis taip ir neatplėšė. Rado jį tik po daugelio metų, bet buvo per daug susigėdęs, kad nueitų atsiprašyti.\n\nGrinčas žvaigždės nesunaikino. Jis tik norėjo, kad bent kartą kas nors ateitų pas jį taip, kaip kadaise jis eidavo pas kitus.",
                        "Kalėdų Senelis užkopė ant Ledinio kalno pats. Jis atsiprašė ir pakvietė Grinčą sudėti paskutinę šukę.");
            case 3:
                return en
                    ? new Spread(3,"Christmas is saved!",
                        "When all twelve shards came together, the star shone again. This time there was a glimmer of green in its light.\n\nThat night the reindeer found their way to every home in the world. For the first time in fifty years, the Grinch sat beside Santa in the sleigh.",
                        "Thank you for making it before midnight!")
                    : new Spread(3,"Kalėdos išgelbėtos!",
                        "Kai visos dvylika šukių susijungė, žvaigždė vėl nušvito, tik šįkart jos šviesoje matėsi ir žalias atspindys.\n\nTą naktį elniai rado kelią į visus pasaulio namus. O rogėse šalia Kalėdų Senelio pirmą kartą per 50 metų sėdėjo Grinčas.",
                        "Ačiū, kad suspėjote iki vidurnakčio!");
            default: throw new System.ArgumentOutOfRangeException(nameof(index));
        }
    }
}
