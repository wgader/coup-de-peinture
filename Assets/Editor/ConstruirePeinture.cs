using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class ConstruirePeinture
{
    const string DossierMat = "Assets/Materials";
    const string DossierPrefab = "Assets/Prefabs";
    const string CheminScene = "Assets/Scenes/Jeu.unity";
    const int CalqueCarte = 5;

    [MenuItem("Outils/Construire Coup de Peinture")]
    public static void Construire()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.playModeStateChanged += ApresLePlay;
            EditorApplication.isPlaying = false;
            return;
        }

        if (!AssetDatabase.IsValidFolder(DossierPrefab))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        AjouterTag("Vide");
        AjouterTag("Bloc");

        Color[] couleurs =
        {
            new Color(1f, 0.15f, 0.6f),
            new Color(0.15f, 0.5f, 1f),
            new Color(0.2f, 0.78f, 0.3f),
            new Color(1f, 0.55f, 0.1f),
        };
        string[] noms = { "Toi", "Bleu", "Vert", "Orange" };
        string[] fichiers = { "Rose", "Bleu", "Vert", "Orange" };
        Material[] zones = new Material[4];
        Material[] traces = new Material[4];
        for (int i = 0; i < 4; i++)
        {
            Color c = couleurs[i];
            zones[i] = Mat("Zone" + fichiers[i], c, 0.5f, c * 0.25f);
            traces[i] = Mat("Trace" + fichiers[i], Color.Lerp(c, Color.white, 0.55f), 0.7f, c * 0.6f);
        }

        Material caseVide = Mat("CaseVide", new Color(0.86f, 0.86f, 0.9f), 0.3f);
        Material bloc = Mat("Bloc", new Color(0.62f, 0.6f, 0.72f), 0.2f);
        Material pierre = Mat("Pierre", new Color(0.6f, 0.58f, 0.66f), 0.1f);
        Material herbe = Mat("Herbe", new Color(0.45f, 0.8f, 0.35f), 0.1f);
        Material tronc = Mat("Tronc", new Color(0.5f, 0.33f, 0.22f), 0.1f);
        Material feuilles = Mat("Feuilles", new Color(0.3f, 0.68f, 0.3f), 0.1f);
        Material feuilles2 = Mat("FeuillesRoses", new Color(1f, 0.6f, 0.78f), 0.1f);
        Material perso = Mat("Perso", new Color(0.98f, 0.96f, 0.98f), 0.4f);
        Material noir = Mat("Noir", new Color(0.08f, 0.06f, 0.1f), 0.6f);
        Material manche = Mat("Manche", new Color(0.35f, 0.35f, 0.4f), 0.4f);
        Material goutteMat = Mat("Goutte", new Color(0.55f, 0.57f, 0.63f), 0.9f);
        Material botCorps = Mat("BotCorps", new Color(0.25f, 0.28f, 0.4f), 0.4f);
        Material turbo = Mat("Turbo", new Color(1f, 0.85f, 0.15f), 0.6f, new Color(0.8f, 0.6f, 0.05f));

        GameObject eclaboussure = PrefabEclaboussure(goutteMat, "Eclaboussure");
        GameObject eclatBot = PrefabEclaboussure(zones[1], "EclatBot");
        GameObject modeleCase = PrefabCase(caseVide);
        GameObject modeleGoutte = PrefabGoutte(goutteMat, eclaboussure);
        GameObject modeleBot = PrefabBot(botCorps, zones[1], noir, manche, eclatBot);
        GameObject modeleBonus = PrefabBonus(turbo, manche);

        EditorSceneManager.OpenScene(CheminScene);

        foreach (string nom in new[] { "Sol", "Partie", "Grille", "Ile", "Blocs", "Plateaux", "Joueur", "Vide", "Generateur",
                                       "GenerateurBonus", "Canvas", "Decor", "Bots", "CameraCarte", "EventSystem" })
        {
            Supprimer(nom);
        }

        GameObject partie = new GameObject("Partie");
        GestionPartie gestion = partie.AddComponent<GestionPartie>();
        gestion.noms = noms;
        gestion.couleurs = couleurs;
        AudioSource source = partie.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        Cube("Ile", null, new Vector3(0f, -1.7f, 0f), new Vector3(44f, 3f, 44f), pierre);

        GameObject plateaux = new GameObject("Plateaux");
        Plateau(plateaux.transform, -8f, 8f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, 10f, -6f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, -12f, -10f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, 14f, 12f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, -16f, 2f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, 4f, 14f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, 2f, -14f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, 16f, -16f, 2f, 2f, 1f, bloc);
        Plateau(plateaux.transform, -4.5f, -6.5f, 3f, 3f, 1f, bloc);
        Plateau(plateaux.transform, 8f, 6f, 4f, 4f, 1f, bloc);
        Plateau(plateaux.transform, 8f, 6f, 2f, 2f, 2f, bloc);
        Plateau(plateaux.transform, -12f, 14f, 4f, 4f, 1f, bloc);
        Plateau(plateaux.transform, -12f, 14f, 2f, 2f, 2f, bloc);
        Plateau(plateaux.transform, 12.5f, 0f, 1f, 6f, 1f, bloc);
        Plateau(plateaux.transform, -9f, -16.5f, 6f, 1f, 1f, bloc);
        Plateau(plateaux.transform, 0f, 7.5f, 4f, 1f, 1f, bloc);

        GameObject grille = new GameObject("Grille");
        Grille g = grille.AddComponent<Grille>();
        g.modeleCase = modeleCase;
        g.gestion = gestion;
        g.largeur = 40;
        g.profondeur = 40;
        g.materielVide = caseVide;
        g.materielsZone = zones;
        g.materielsTrace = traces;
        gestion.grille = g;

        GameObject joueur = ConstruireJoueur(perso, zones[0], noir, manche, gestion, g);

        GameObject vide = new GameObject("Vide");
        vide.tag = "Vide";
        vide.transform.position = new Vector3(0f, -8f, 0f);
        BoxCollider zone = vide.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.size = new Vector3(200f, 2f, 200f);

        GameObject generateur = new GameObject("Generateur");
        Generateur gen = generateur.AddComponent<Generateur>();
        gen.modele = modeleGoutte;
        gen.gestion = gestion;
        gen.intervalle = 4f;
        gen.intervalleMin = 2.5f;
        gen.acceleration = 0.01f;
        gen.demiTaille = 19.5f;
        gen.hauteur = 14f;
        gen.dureeDeVie = 6f;

        GameObject generateurBonus = new GameObject("GenerateurBonus");
        Generateur genBonus = generateurBonus.AddComponent<Generateur>();
        genBonus.modele = modeleBonus;
        genBonus.gestion = gestion;
        genBonus.intervalle = 8f;
        genBonus.intervalleMin = 8f;
        genBonus.acceleration = 0f;
        genBonus.demiTaille = 18f;
        genBonus.hauteur = 20f;
        genBonus.dureeDeVie = 10f;
        genBonus.auSol = true;

        GameObject bots = new GameObject("Bots");
        ApparitionBots apparition = bots.AddComponent<ApparitionBots>();
        apparition.modeleBot = modeleBot;
        apparition.gestion = gestion;
        apparition.grille = g;
        apparition.joueur = joueur.GetComponent<Peintre>();

        GameObject decor = new GameObject("Decor");
        Random.State ancien = Random.state;
        Random.InitState(7);
        for (int i = 0; i < 28; i++)
        {
            float le = Random.Range(-21f, 21f);
            float cote = Random.value < 0.5f ? -21f : 21f;
            Vector3 p = (i % 2 == 0) ? new Vector3(le, -0.2f, cote) : new Vector3(cote, -0.2f, le);
            if (i % 3 == 0)
            {
                float t = Random.Range(0.6f, 1.1f);
                GameObject roche = Cube("Rocher", decor.transform, p + new Vector3(0f, t * 0.4f, 0f), new Vector3(t, t * 0.8f, t), pierre);
                roche.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 90f), 0f);
            }
            else
            {
                Arbre(decor.transform, p, Random.Range(0.8f, 1.3f), tronc, Random.value < 0.3f ? feuilles2 : feuilles);
            }
        }
        Random.state = ancien;

        Ilot(decor.transform, new Vector3(-32f, -2f, 18f), 4f, pierre, herbe, tronc, feuilles);
        Ilot(decor.transform, new Vector3(31f, -1f, 22f), 3f, pierre, herbe, tronc, feuilles2);
        Ilot(decor.transform, new Vector3(33f, -4f, -12f), 4.5f, pierre, herbe, tronc, feuilles);
        Ilot(decor.transform, new Vector3(-30f, -5f, -20f), 3f, pierre, herbe, tronc, feuilles2);
        Ilot(decor.transform, new Vector3(-6f, -3f, 34f), 2.5f, pierre, herbe, tronc, feuilles);
        Ilot(decor.transform, new Vector3(8f, -6f, -32f), 3.5f, pierre, herbe, tronc, feuilles);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.6f, 0.8f, 0.98f);
            cam.transform.position = new Vector3(0.5f, 14f, -9.5f);
            cam.cullingMask = ~(1 << CalqueCarte);
            SuivreJoueur suivi = cam.GetComponent<SuivreJoueur>();
            if (suivi == null)
            {
                suivi = cam.gameObject.AddComponent<SuivreJoueur>();
            }
            suivi.cible = joueur.transform;
            suivi.decalage = new Vector3(0f, 14f, -10f);
            cam.transform.LookAt(joueur.transform);

            UniversalAdditionalCameraData donnees = cam.GetComponent<UniversalAdditionalCameraData>();
            if (donnees != null)
            {
                donnees.renderPostProcessing = true;
            }
        }

        RenderTexture texteCarte = TextureCarte();
        GameObject carte = new GameObject("CameraCarte");
        carte.transform.position = new Vector3(0f, 40f, 0f);
        carte.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Camera camCarte = carte.AddComponent<Camera>();
        camCarte.orthographic = true;
        camCarte.orthographicSize = 21f;
        camCarte.clearFlags = CameraClearFlags.SolidColor;
        camCarte.backgroundColor = new Color(0.6f, 0.8f, 0.98f);
        camCarte.targetTexture = texteCarte;
        camCarte.depth = -2f;

        AjouterBloom();
        ConstruireInterface(gestion, texteCarte);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Coup de Peinture : scène construite.");
    }

    static void ApresLePlay(PlayModeStateChange etat)
    {
        if (etat != PlayModeStateChange.EnteredEditMode)
        {
            return;
        }

        EditorApplication.playModeStateChanged -= ApresLePlay;
        Construire();
    }

    static GameObject ConstruireJoueur(Material perso, Material rose, Material noir, Material manche, GestionPartie gestion, Grille grille)
    {
        Transform rouleau;
        GameObject joueur = ConstruirePerso("Joueur", perso, rose, noir, manche, false, out rouleau);
        joueur.tag = "Player";
        joueur.transform.position = new Vector3(0.5f, 1f, 0.5f);

        Peintre peintre = joueur.AddComponent<Peintre>();
        peintre.numero = 0;
        peintre.grille = grille;
        peintre.gestion = gestion;

        Joueur script = joueur.AddComponent<Joueur>();
        script.rouleau = rouleau;
        return joueur;
    }

    static GameObject PrefabBot(Material corps, Material couleur, Material noir, Material manche, GameObject eclat)
    {
        Transform rouleau;
        GameObject bot = ConstruirePerso("Bot", corps, couleur, noir, manche, true, out rouleau);
        bot.AddComponent<Peintre>();
        Bot script = bot.AddComponent<Bot>();
        script.rouleau = rouleau;
        script.eclat = eclat;
        return Sauver(bot, "Bot");
    }

    static GameObject ConstruirePerso(string nom, Material perso, Material couleur, Material noir, Material manche, bool fache, out Transform rouleauSortie)
    {
        GameObject joueur = new GameObject(nom);

        CapsuleCollider capsule = joueur.AddComponent<CapsuleCollider>();
        capsule.radius = 0.4f;
        capsule.height = 1f;
        capsule.sharedMaterial = MatPhysique();

        Rigidbody corps = joueur.AddComponent<Rigidbody>();
        corps.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        corps.interpolation = RigidbodyInterpolation.Interpolate;
        corps.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        Cube("Corps", joueur.transform, new Vector3(0f, -0.05f, 0f), new Vector3(0.8f, 0.7f, 0.8f), perso, true);
        Cube("Chapeau", joueur.transform, new Vector3(0f, 0.38f, 0f), new Vector3(0.84f, 0.24f, 0.84f), couleur, true);
        Cube("OeilGauche", joueur.transform, new Vector3(-0.16f, 0.08f, 0.41f), new Vector3(0.1f, 0.16f, 0.04f), noir, true);
        Cube("OeilDroit", joueur.transform, new Vector3(0.16f, 0.08f, 0.41f), new Vector3(0.1f, 0.16f, 0.04f), noir, true);
        Cube("Bouche", joueur.transform, new Vector3(0f, -0.08f, 0.41f), new Vector3(0.12f, 0.04f, 0.04f), noir, true);
        Cube("Pied1", joueur.transform, new Vector3(-0.2f, -0.45f, 0f), new Vector3(0.2f, 0.1f, 0.3f), perso, true);
        Cube("Pied2", joueur.transform, new Vector3(0.2f, -0.45f, 0f), new Vector3(0.2f, 0.1f, 0.3f), perso, true);

        if (fache)
        {
            GameObject s1 = Cube("SourcilGauche", joueur.transform, new Vector3(-0.16f, 0.2f, 0.41f), new Vector3(0.16f, 0.04f, 0.04f), noir, true);
            s1.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            GameObject s2 = Cube("SourcilDroit", joueur.transform, new Vector3(0.16f, 0.2f, 0.41f), new Vector3(0.16f, 0.04f, 0.04f), noir, true);
            s2.transform.localRotation = Quaternion.Euler(0f, 0f, 25f);
        }

        GameObject tige = Cube("Manche", joueur.transform, new Vector3(0f, -0.15f, 0.62f), new Vector3(0.06f, 0.06f, 0.5f), manche, true);
        tige.transform.localRotation = Quaternion.Euler(25f, 0f, 0f);

        GameObject rouleau = new GameObject("Rouleau");
        rouleau.transform.SetParent(joueur.transform, false);
        rouleau.transform.localPosition = new Vector3(0f, -0.32f, 0.85f);
        GameObject cylindre = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylindre.name = "Cylindre";
        Object.DestroyImmediate(cylindre.GetComponent<Collider>());
        cylindre.transform.SetParent(rouleau.transform, false);
        cylindre.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        cylindre.transform.localScale = new Vector3(0.34f, 0.35f, 0.34f);
        cylindre.GetComponent<Renderer>().sharedMaterial = couleur;

        GameObject repere = Cube("Repere", joueur.transform, new Vector3(0f, 3f, 0f), new Vector3(1.8f, 0.1f, 1.8f), couleur, true);
        repere.layer = CalqueCarte;

        rouleauSortie = rouleau.transform;
        return joueur;
    }

    static void ConstruireInterface(GestionPartie gestion, RenderTexture texteCarte)
    {
        Font police = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite arrondi = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler echelle = canvasObj.AddComponent<CanvasScaler>();
        echelle.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        echelle.referenceResolution = new Vector2(1920f, 1080f);
        echelle.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        Image fond = ImageUI("BarreFond", canvasObj.transform, arrondi, new Color(1f, 1f, 1f, 0.9f));
        Ancrer(fond.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(760f, 64f));

        Image barre = ImageUI("Barre", fond.transform, arrondi, gestion.couleurs[0]);
        barre.type = Image.Type.Filled;
        barre.fillMethod = Image.FillMethod.Horizontal;
        barre.fillOrigin = (int)Image.OriginHorizontal.Left;
        barre.fillAmount = 0f;
        Etirer(barre.rectTransform, 6f);

        Text progres = TexteUI("TexteProgres", fond.transform, police, 36, new Color(0.25f, 0.18f, 0.3f));
        progres.text = "0 % / 50 %";
        Etirer(progres.rectTransform, 0f);

        Image fondTemps = ImageUI("TempsFond", canvasObj.transform, arrondi, new Color(0.2f, 0.18f, 0.3f, 0.85f));
        Ancrer(fondTemps.rectTransform, new Vector2(1f, 1f), new Vector2(-130f, -55f), new Vector2(200f, 64f));
        Text temps = TexteUI("TexteTemps", fondTemps.transform, police, 38, Color.white);
        temps.text = "2:30";
        Etirer(temps.rectTransform, 0f);

        Image fondVies = ImageUI("ViesFond", canvasObj.transform, arrondi, new Color(0.2f, 0.18f, 0.3f, 0.85f));
        Ancrer(fondVies.rectTransform, new Vector2(1f, 1f), new Vector2(-130f, -130f), new Vector2(200f, 64f));
        Text vies = TexteUI("TexteVies", fondVies.transform, police, 34, new Color(1f, 0.55f, 0.75f));
        vies.text = "Vies : 3";
        Etirer(vies.rectTransform, 0f);

        Image cadre = ImageUI("CarteCadre", canvasObj.transform, arrondi, new Color(0.2f, 0.18f, 0.3f, 0.85f));
        Ancrer(cadre.rectTransform, new Vector2(0f, 1f), new Vector2(175f, -175f), new Vector2(310f, 310f));
        GameObject carteObj = new GameObject("Carte", typeof(RectTransform));
        carteObj.transform.SetParent(cadre.transform, false);
        RawImage carte = carteObj.AddComponent<RawImage>();
        carte.texture = texteCarte;
        Etirer(carte.rectTransform, 8f);

        Image fondClassement = ImageUI("ClassementFond", canvasObj.transform, arrondi, new Color(0.2f, 0.18f, 0.3f, 0.85f));
        Ancrer(fondClassement.rectTransform, new Vector2(0f, 1f), new Vector2(175f, -445f), new Vector2(310f, 210f));
        Text classement = TexteUI("TexteClassement", fondClassement.transform, police, 32, Color.white);
        classement.alignment = TextAnchor.MiddleLeft;
        classement.lineSpacing = 1.1f;
        classement.text = "1. Toi  0 %";
        Etirer(classement.rectTransform, 24f);

        Text regle = TexteUI("TexteRegle", canvasObj.transform, police, 30, Color.white);
        regle.text = "Sors de ta zone et reviens : tout ce que tu entoures est à toi.\nMarche sur la trace d'un bot pour l'éliminer… et protège la tienne !";
        Ancrer(regle.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(1400f, 90f));
        Outline contourRegle = regle.gameObject.AddComponent<Outline>();
        contourRegle.effectColor = new Color(0.25f, 0.18f, 0.3f);
        contourRegle.effectDistance = new Vector2(2f, -2f);

        Text bonus = TexteUI("TexteBonus", canvasObj.transform, police, 54, new Color(1f, 0.85f, 0.2f));
        bonus.text = "";
        Ancrer(bonus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(900f, 90f));
        Outline contourBonus = bonus.gameObject.AddComponent<Outline>();
        contourBonus.effectColor = new Color(0.8f, 0.05f, 0.45f);
        contourBonus.effectDistance = new Vector2(3f, -3f);

        Color violet = new Color(0.2f, 0.18f, 0.3f);
        Color rose = gestion.couleurs[0];

        GameObject debut = Voile("EcranDebut", canvasObj.transform);
        Image carteDebut = ImageUI("Fiche", debut.transform, arrondi, new Color(1f, 0.97f, 0.93f));
        Ancrer(carteDebut.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100f, 760f));

        Text titre = TexteUI("Titre", carteDebut.transform, police, 110, rose);
        titre.text = "COUP DE PEINTURE";
        Ancrer(titre.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(1000f, 140f));
        Outline contourTitre = titre.gameObject.AddComponent<Outline>();
        contourTitre.effectColor = violet;
        contourTitre.effectDistance = new Vector2(5f, -5f);

        Text sousTitre = TexteUI("SousTitre", carteDebut.transform, police, 34, violet);
        sousTitre.fontStyle = FontStyle.Italic;
        sousTitre.text = "Trois bots veulent ton île. Repeins-la avant eux !";
        Ancrer(sousTitre.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -200f), new Vector2(1000f, 50f));

        string[] regles =
        {
            "Sors de ta zone : tu laisses une trace.",
            "Reviens chez toi : tout ce que tu entoures est à toi.",
            "Marche sur la trace d'un bot (ou enferme-le) : il est éliminé.",
            "Si un bot touche TA trace : -1 vie. Tu en as 3.",
            "50 % de l'île, ou la plus grande zone à la fin du chrono : gagné !",
        };
        for (int i = 0; i < regles.Length; i++)
        {
            float y = -290f - i * 62f;
            Image puce = ImageUI("Puce" + i, carteDebut.transform, arrondi, gestion.couleurs[i % gestion.couleurs.Length]);
            Ancrer(puce.rectTransform, new Vector2(0f, 1f), new Vector2(110f, y), new Vector2(34f, 34f));
            Text ligne = TexteUI("Regle" + i, carteDebut.transform, police, 32, violet);
            ligne.fontStyle = FontStyle.Normal;
            ligne.alignment = TextAnchor.MiddleLeft;
            ligne.text = regles[i];
            Ancrer(ligne.rectTransform, new Vector2(0f, 1f), new Vector2(590f, y), new Vector2(900f, 50f));
        }

        Text touches = TexteUI("Touches", carteDebut.transform, police, 28, new Color(0.45f, 0.4f, 0.5f));
        touches.text = "ZQSD / flèches : bouger     Espace : sauter     Pots jaunes : turbo";
        Ancrer(touches.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 175f), new Vector2(1000f, 40f));

        Button jouer = Bouton("BoutonJouer", carteDebut.transform, arrondi, police, "JOUER", rose);
        Ancrer(jouer.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 95f), new Vector2(360f, 96f));
        UnityEditor.Events.UnityEventTools.AddPersistentListener(jouer.onClick, gestion.Commencer);

        Text entree = TexteUI("Entree", carteDebut.transform, police, 24, new Color(0.45f, 0.4f, 0.5f));
        entree.fontStyle = FontStyle.Normal;
        entree.text = "(ou Entrée)";
        Ancrer(entree.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(400f, 30f));

        GameObject finObj = Voile("EcranFin", canvasObj.transform);
        Image carteFin = ImageUI("Fiche", finObj.transform, arrondi, new Color(1f, 0.97f, 0.93f));
        Ancrer(carteFin.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1150f, 720f));

        Image bandeau = ImageUI("Bandeau", carteFin.transform, arrondi, violet);
        Ancrer(bandeau.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(1150f, 200f));
        Text fin = TexteUI("TexteFin", bandeau.transform, police, 120, Color.white);
        fin.text = "";
        Etirer(fin.rectTransform, 0f);
        Outline contour = fin.gameObject.AddComponent<Outline>();
        contour.effectColor = new Color(0.08f, 0.06f, 0.12f);
        contour.effectDistance = new Vector2(5f, -5f);

        Text detail = TexteUI("TexteDetailFin", carteFin.transform, police, 34, violet);
        detail.fontStyle = FontStyle.Normal;
        detail.lineSpacing = 1.15f;
        detail.supportRichText = true;
        detail.text = "";
        Ancrer(detail.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(1080f, 380f));

        Button rejouer = Bouton("BoutonRejouer", carteFin.transform, arrondi, police, "REJOUER", rose);
        Ancrer(rejouer.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(-170f, 80f), new Vector2(300f, 90f));
        UnityEditor.Events.UnityEventTools.AddPersistentListener(rejouer.onClick, gestion.Rejouer);

        Button quitter = Bouton("BoutonQuitter", carteFin.transform, arrondi, police, "QUITTER", new Color(0.55f, 0.52f, 0.6f));
        Ancrer(quitter.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(170f, 80f), new Vector2(300f, 90f));
        UnityEditor.Events.UnityEventTools.AddPersistentListener(quitter.onClick, gestion.Quitter);

        Text touR = TexteUI("ToucheR", carteFin.transform, police, 22, new Color(0.45f, 0.4f, 0.5f));
        touR.fontStyle = FontStyle.Normal;
        touR.text = "(ou R)";
        Ancrer(touR.rectTransform, new Vector2(0.5f, 0f), new Vector2(-170f, 20f), new Vector2(300f, 26f));

        GameObject systeme = new GameObject("EventSystem");
        systeme.AddComponent<UnityEngine.EventSystems.EventSystem>();
        systeme.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        gestion.ecranDebut = debut;
        gestion.ecranFin = finObj;
        gestion.texteDetailFin = detail;
        gestion.texteBonus = bonus;
        gestion.texteProgres = progres;
        gestion.texteTemps = temps;
        gestion.texteFin = fin;
        gestion.texteVies = vies;
        gestion.texteClassement = classement;
        gestion.barre = barre;
    }

    static Image ImageUI(string nom, Transform parent, Sprite sprite, Color couleur)
    {
        GameObject o = new GameObject(nom, typeof(RectTransform));
        o.transform.SetParent(parent, false);
        Image i = o.AddComponent<Image>();
        i.sprite = sprite;
        i.type = Image.Type.Sliced;
        i.color = couleur;
        return i;
    }

    static GameObject Voile(string nom, Transform parent)
    {
        GameObject o = new GameObject(nom, typeof(RectTransform));
        o.transform.SetParent(parent, false);
        Image voile = o.AddComponent<Image>();
        voile.color = new Color(0.1f, 0.08f, 0.16f, 0.72f);
        Etirer(voile.rectTransform, 0f);
        return o;
    }

    static Button Bouton(string nom, Transform parent, Sprite sprite, Font police, string texte, Color couleur)
    {
        Image fond = ImageUI(nom, parent, sprite, couleur);
        Button b = fond.gameObject.AddComponent<Button>();
        ColorBlock teintes = b.colors;
        teintes.highlightedColor = new Color(1.1f, 1.1f, 1.1f);
        teintes.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        b.colors = teintes;

        Shadow ombre = fond.gameObject.AddComponent<Shadow>();
        ombre.effectColor = new Color(0f, 0f, 0f, 0.35f);
        ombre.effectDistance = new Vector2(0f, -6f);

        Text t = TexteUI("Texte", fond.transform, police, 44, Color.white);
        t.text = texte;
        Etirer(t.rectTransform, 0f);
        return b;
    }

    static Text TexteUI(string nom, Transform parent, Font police, int taille, Color couleur)
    {
        GameObject o = new GameObject(nom, typeof(RectTransform));
        o.transform.SetParent(parent, false);
        Text t = o.AddComponent<Text>();
        t.font = police;
        t.fontSize = taille;
        t.fontStyle = FontStyle.Bold;
        t.color = couleur;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static void Ancrer(RectTransform r, Vector2 ancre, Vector2 position, Vector2 taille)
    {
        r.anchorMin = ancre;
        r.anchorMax = ancre;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = position;
        r.sizeDelta = taille;
    }

    static void Etirer(RectTransform r, float marge)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(marge, marge);
        r.offsetMax = new Vector2(-marge, -marge);
    }

    static GameObject PrefabCase(Material vide)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = "Case";
        o.transform.localScale = new Vector3(0.96f, 0.4f, 0.96f);
        o.GetComponent<Renderer>().sharedMaterial = vide;
        o.AddComponent<Case>();
        return Sauver(o, "Case");
    }

    static GameObject PrefabGoutte(Material mat, GameObject eclaboussure)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        o.name = "Goutte";
        o.transform.localScale = new Vector3(0.7f, 0.95f, 0.7f);
        o.GetComponent<Renderer>().sharedMaterial = mat;
        o.AddComponent<Rigidbody>();
        Goutte g = o.AddComponent<Goutte>();
        g.eclaboussure = eclaboussure;
        return Sauver(o, "Goutte");
    }

    static GameObject PrefabBonus(Material turbo, Material manche)
    {
        GameObject o = new GameObject("Bonus");
        BoxCollider zone = o.AddComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.size = new Vector3(1f, 1.2f, 1f);

        GameObject pot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pot.name = "Pot";
        Object.DestroyImmediate(pot.GetComponent<Collider>());
        pot.transform.SetParent(o.transform, false);
        pot.transform.localScale = new Vector3(0.55f, 0.3f, 0.55f);
        pot.GetComponent<Renderer>().sharedMaterial = turbo;

        Cube("Anse", o.transform, new Vector3(0f, 0.38f, 0f), new Vector3(0.6f, 0.06f, 0.06f), manche, true);
        Cube("Eclair", o.transform, new Vector3(0f, 0f, 0.29f), new Vector3(0.12f, 0.36f, 0.04f), manche, true)
            .transform.localRotation = Quaternion.Euler(0f, 0f, 25f);

        o.AddComponent<Bonus>();
        return Sauver(o, "Bonus");
    }

    static GameObject PrefabEclaboussure(Material mat, string nom)
    {
        GameObject o = new GameObject(nom);
        ParticleSystem ps = o.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
        main.startColor = Color.white;
        main.gravityModifier = 1.5f;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });

        ParticleSystem.ShapeModule forme = ps.shape;
        forme.shapeType = ParticleSystemShapeType.Hemisphere;
        forme.radius = 0.3f;
        o.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

        ParticleSystemRenderer rendu = o.GetComponent<ParticleSystemRenderer>();
        rendu.renderMode = ParticleSystemRenderMode.Mesh;
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rendu.mesh = cube.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(cube);
        rendu.sharedMaterial = mat;

        return Sauver(o, nom);
    }

    static PhysicsMaterial MatPhysique()
    {
        string chemin = DossierMat + "/Glisse.physicMaterial";
        PhysicsMaterial m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(chemin);
        if (m == null)
        {
            m = new PhysicsMaterial("Glisse");
            AssetDatabase.CreateAsset(m, chemin);
        }
        m.dynamicFriction = 0f;
        m.staticFriction = 0f;
        m.frictionCombine = PhysicsMaterialCombine.Minimum;
        m.bounciness = 0f;
        EditorUtility.SetDirty(m);
        return m;
    }

    static RenderTexture TextureCarte()
    {
        string chemin = DossierMat + "/Carte.renderTexture";
        RenderTexture t = AssetDatabase.LoadAssetAtPath<RenderTexture>(chemin);
        if (t == null)
        {
            t = new RenderTexture(512, 512, 24);
            AssetDatabase.CreateAsset(t, chemin);
        }
        return t;
    }

    static GameObject Sauver(GameObject o, string nom)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(o, DossierPrefab + "/" + nom + ".prefab");
        Object.DestroyImmediate(o);
        return prefab;
    }

    static Material Mat(string nom, Color couleur, float lissage, Color? emission = null)
    {
        string chemin = DossierMat + "/" + nom + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, chemin);
        }
        m.SetColor("_BaseColor", couleur);
        m.SetFloat("_Smoothness", lissage);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Cube(string nom, Transform parent, Vector3 position, Vector3 taille, Material mat, bool sansCollider = false)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = nom;
        if (parent != null)
        {
            o.transform.SetParent(parent, false);
            o.transform.localPosition = position;
        }
        else
        {
            o.transform.position = position;
        }
        o.transform.localScale = taille;
        o.GetComponent<Renderer>().sharedMaterial = mat;
        if (sansCollider)
        {
            Object.DestroyImmediate(o.GetComponent<Collider>());
        }
        return o;
    }

    static void Plateau(Transform parent, float x, float z, float largeur, float profondeur, float hauteur, Material mat)
    {
        GameObject b = Cube("Bloc", parent, new Vector3(x, -0.2f + hauteur / 2f, z), new Vector3(largeur, hauteur, profondeur), mat);
        b.tag = "Bloc";
    }

    static void Arbre(Transform parent, Vector3 p, float t, Material tronc, Material feuilles)
    {
        GameObject arbre = new GameObject("Arbre");
        arbre.transform.SetParent(parent, false);
        arbre.transform.position = p;
        Cube("Tronc", arbre.transform, new Vector3(0f, 0.6f * t, 0f), new Vector3(0.35f, 1.2f, 0.35f) * t, tronc);
        Cube("Feuilles", arbre.transform, new Vector3(0f, 1.5f * t, 0f), new Vector3(1.3f, 1f, 1.3f) * t, feuilles, true);
        Cube("Haut", arbre.transform, new Vector3(0f, 2.15f * t, 0f), new Vector3(0.8f, 0.6f, 0.8f) * t, feuilles, true);
    }

    static void Ilot(Transform parent, Vector3 p, float t, Material pierre, Material herbe, Material tronc, Material feuilles)
    {
        GameObject ilot = new GameObject("Ilot");
        ilot.transform.SetParent(parent, false);
        ilot.transform.position = p;
        Cube("Roche", ilot.transform, new Vector3(0f, -t * 0.45f, 0f), new Vector3(t, t * 0.9f, t), pierre, true);
        Cube("Herbe", ilot.transform, new Vector3(0f, 0.15f, 0f), new Vector3(t + 0.1f, 0.3f, t + 0.1f), herbe, true);
        Cube("Tronc", ilot.transform, new Vector3(0f, 0.8f, 0f), new Vector3(0.3f, 1f, 0.3f), tronc, true);
        Cube("Feuilles", ilot.transform, new Vector3(0f, 1.6f, 0f), new Vector3(1.2f, 1f, 1.2f), feuilles, true);
    }

    static void Supprimer(string nom)
    {
        GameObject o = GameObject.Find(nom);
        while (o != null)
        {
            Object.DestroyImmediate(o);
            o = GameObject.Find(nom);
        }
    }

    static void AjouterTag(string tag)
    {
        SerializedObject gestionTags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = gestionTags.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
            {
                return;
            }
        }
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        gestionTags.ApplyModifiedProperties();
    }

    static void AjouterBloom()
    {
        Volume volume = Object.FindAnyObjectByType<Volume>();
        if (volume == null || volume.sharedProfile == null)
        {
            return;
        }
        VolumeProfile profil = volume.sharedProfile;
        Bloom bloom;
        if (!profil.TryGet(out bloom))
        {
            bloom = profil.Add<Bloom>(true);
        }
        bloom.active = true;
        bloom.intensity.Override(0.6f);
        bloom.threshold.Override(0.9f);
        EditorUtility.SetDirty(profil);
    }
}
