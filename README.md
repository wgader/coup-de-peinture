# Coup de Peinture

Jeu 3D fait avec Unity **6000.5.10f1** (projet final, BUT3 MMI, IUT de Limoges).

Ouvrir le projet dans Unity Hub, puis la scène `Assets/Scenes/Jeu.unity` et lancer Play.

Tu es un petit cube rose avec un rouleau, sur une île qui flotte dans le ciel. Trois bots (bleu, vert, orange) veulent la même île.

**La règle** : quand tu sors de ta zone, tu laisses une trace claire. Reviens dans ta zone : la trace et tout ce qu'elle entoure deviennent à toi.
Marche sur la trace d'un bot, rentre-lui dedans pendant qu'il peint ou enferme-le dans ta boucle : il est éliminé, il perd toute sa zone et revient un peu plus tard.
Mais si un bot marche sur TA trace, tu perds une vie (3 vies) et tu reviens chez toi. Tu peux aussi écraser un bot en lui sautant sur la tête.
Les plateaux et les pyramides ont des cases dessus : il faut sauter. Les gouttes grises effacent la peinture, les pots jaunes donnent un turbo.

**Les touches** : Entrée ou Espace pour commencer, ZQSD ou les flèches pour se déplacer, Espace pour sauter, R pour recommencer à la fin.

**Finir** : 50 % de l'île = Gagné. À la fin du chrono (2 min 30), tu gagnes si tu as la plus grande zone. Plus de vies = Perdu.
