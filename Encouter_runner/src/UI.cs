namespace Encounter_runner;

class UI
{
  public static string DifficultyName(Difficulty difficulty) => difficulty switch
  {
    Difficulty.Easy => "facile",
    Difficulty.Medium => "moyenne",
    Difficulty.Hard => "difficile",
    Difficulty.Deadly => "mortelle",
    _ => difficulty.ToString()
  };

    public static void PrintHelp()
    {
        Console.WriteLine("""
            Rencontre — préparation de rencontres et suivi de combat pour D&D 5e

            Utilisation :
              dotnet run -- --players 4 --level 3 --enemy "goblin:3"
              dotnet run -- --players 4 --levels 2,3,3,4 --difficulty hard --plan

            Options :
              --players <n>          Nombre de joueurs (obligatoire)
              --level <n>            Niveau commun du groupe (1 à 20)
              --levels <n,...>       Niveaux individuels, un par joueur
              --difficulty <nom>     easy (facile), medium (moyenne), hard (difficile), deadly (mortelle)
              --enemy <nom[:n]>      Ajouter un ennemi; répéter pour plusieurs types
              -r, --random [type]    Choisir des ennemis au hasard, par type/catégorie
              -c, --count <n>        Nombre d'ennemis aléatoires (différents par défaut)
              --same                 Répéter le même ennemi (avec --random)
              --subtype <nom>        Filtrer par sous-type
              --category <nom>       Filtrer par catégorie de la base
              --cr-min <valeur>      FP minimal des ennemis aléatoires
              --cr-max <valeur>      FP maximal des ennemis aléatoires
              --enemy-json <fichier> Charger un fichier JSON d'ennemis (répétable)
              --database <dossier>   Remplacer conf/Enemy_Database/enemies
              --player-name <noms>   Noms des joueurs, séparés par des virgules
              --player-hp <pv,...>   Points de vie maximum facultatifs
              --plan                 Proposer une rencontre sans lancer le combat
              --list-enemies         Afficher les ennemis et leur FP, puis quitter
              --verbose              Afficher la base et les seuils d'XP
              -h, --help             Afficher cette aide
              --man                  Afficher le manuel complet
            """);
    }

    public static void PrintManual()
    {
        PrintHelp();
        Console.WriteLine("""

            Commandes de combat (séparer plusieurs actions par des points-virgules) :
              d <cible> <nombre>           Infliger des dégâts (damage)
              h <cible> <nombre>           Soigner (heal)
              i <cible>                    Neutraliser (incapa)
              k <cible>                    Vaincre (kill)
              help                         Afficher les commandes pendant le combat
              end                          Terminer le tour

            Exemple : d Goblin 5 ou d Goblin 1 5 end.
            Un nom abrégé fonctionne s'il désigne un seul combattant.
            Utilisez le nom du joueur ou « Player 1 » pour le cibler.

            Le suivi des PV des joueurs est facultatif. Fournissez --player-hp avec
            un maximum par joueur, séparé par des virgules, pour suivre dégâts et soins.
            Les PV, la classe d'armure, les capacités et l'initiative des ennemis viennent du JSON.
            L'initiative des ennemis est lancée automatiquement; saisissez celle des joueurs
            à l'invite. Le combat prend fin si tous les ennemis sont vaincus ou si tous les
            joueurs sont neutralisés/vaincus. Ctrl+C permet de quitter à tout moment.
            """);
    }
}
