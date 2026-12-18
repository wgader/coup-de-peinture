# Coup de Peinture

Projet final du cours de jeu 3D (BUT3 MMI, IUT de Limoges), fait avec Unity **6000.5.10f1**.

Pour lancer le jeu : ouvrir le dossier dans Unity Hub, ouvrir la scène `Assets/Scenes/Jeu.unity`, puis cliquer sur Play.

## L'idée

C'est un jeu de territoire, un peu comme les jeux « .io » où on agrandit sa zone en faisant des boucles, mais en 3D et avec des sauts. On joue un petit cube rose avec un rouleau de peinture, sur une île qui flotte. Trois bots (bleu, vert, orange) essaient de peindre la même île.

Quand on sort de sa zone, on laisse une trace. Quand on revient chez soi, la trace et tout ce qu'elle entoure deviennent à nous. Si un bot marche sur notre trace, on perd une vie. À l'inverse, on élimine un bot en coupant sa trace, en lui fonçant dessus pendant qu'il peint ou en lui sautant sur la tête.

On gagne en prenant 50 % de l'île, ou en ayant la plus grande zone à la fin du chrono (2 min 30). On perd quand on n'a plus de vies, ou si un bot a plus de terrain à la fin.

Les touches : Entrée ou Espace pour commencer, ZQSD ou les flèches pour bouger, Espace pour sauter, R pour rejouer.

## Ce qui marche

- Le déplacement au clavier et le saut, avec un Rigidbody.
- La peinture des cases, la trace, et le remplissage de la zone quand on ferme une boucle.
- Les trois bots. Ils font leurs propres boucles, viennent couper ma trace quand elle est proche et rentrent chez eux quand je m'approche de la leur. Un bot éliminé explose, et un autre revient quelques secondes plus tard.
- Les collisions et les triggers. Tomber dans le vide fait perdre une vie, sauter sur un bot l'écrase, les pots jaunes donnent un turbo et les gouttes grises effacent la peinture.
- Les objets créés pendant la partie avec `Instantiate` : les cases de la grille, les bots, les gouttes, les bonus et les effets.
- L'interface : un écran de départ avec la règle, le chrono, les vies, le pourcentage, le classement en direct, et un écran de fin avec quelques stats.
- Les sons : saut, vie perdue, élimination, turbo, boucle fermée, victoire et défaite, avec une musique de fond.

## Ce qui a été difficile ou n'est pas parfait

- Après un saut, le perso pouvait passer au-dessus de certaines cases et laisser une trace avec des trous. J'ai dû remplir les cases sautées entre deux positions.
- Les bots se coinçaient parfois contre un plateau ou un bord. Maintenant, ils sautent devant un obstacle et passent au point suivant s'ils bloquent trop longtemps. Ça marche la plupart du temps, mais ils peuvent encore hésiter un peu.
- L'IA des bots reste simple : ils tracent des rectangles et n'anticipent pas. Un joueur attentif comprend vite comment les piéger.
- Il n'y a qu'une seule île, et pas de menu d'options (volume, difficulté).
- J'avais ouvert le projet avec une version plus récente d'Unity, et j'ai dû le remettre en 6000.5.10f1 pour qu'il s'ouvre en salle.
