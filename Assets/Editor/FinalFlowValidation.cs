using System;
using System.Collections;
using System.Linq;
using MonsterSandbox;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class FinalFlowValidation
{
    static IEnumerator checks;
    static double timeout;
    static FinalFlowValidation()
    {
        EditorApplication.playModeStateChanged += state => {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("FinalCheck",false)) return;
            checks=Check(); timeout=EditorApplication.timeSinceStartup+150;
            EditorApplication.update += Tick;
        };
    }
    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Run validation in batch mode.");
        EditorSceneManager.OpenScene("Assets/Scenes/FinalGame.unity");
        SessionState.SetBool("FinalCheck",true);
        EditorApplication.isPlaying=true;
    }
    static void Tick()
    {
        try
        {
            if(EditorApplication.timeSinceStartup>timeout) throw new Exception("Timeout in "+SceneManager.GetActiveScene().name);
            if(checks.MoveNext()) return;
            End(0);
        }
        catch(Exception e){ Debug.LogException(e); End(1); }
    }
    static void End(int code)
    {
        EditorApplication.update-=Tick;
        SessionState.SetBool("FinalCheck",false);
        EditorApplication.Exit(code);
    }
    static void Verify(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
        Debug.Log("FLOW_PASS "+message);
    }
    static void Capture(string path)
    {
        var camera = Camera.main;
        var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
        var target = new RenderTexture(1280,720,24);
        camera.targetTexture=target;
        foreach(var c in canvases)
        {
            c.renderMode=RenderMode.ScreenSpaceCamera;
            c.worldCamera=camera;
            c.planeDistance=camera.nearClipPlane+.1f;
        }
        Canvas.ForceUpdateCanvases();
        camera.Render();
        var previous=RenderTexture.active;
        RenderTexture.active=target;
        var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
        image.Apply();
        System.IO.File.WriteAllBytes(path,image.EncodeToPNG());
        RenderTexture.active=previous;
        camera.targetTexture=null;
        foreach(var c in canvases) c.renderMode=RenderMode.ScreenSpaceOverlay;
        Object.Destroy(image); Object.Destroy(target);
    }

    static IEnumerator Check()
    {
        yield return null;
        for(int round=0;round<2;round++)
        {
            var menu=Object.FindFirstObjectByType<MenuManager>();
            Verify(!menu.controlsPanel.activeSelf && !menu.entitiesPanel.activeSelf,"Clean menu");
            if(round==0) Capture("Logs/final-menu.png");
            yield return null;
            menu.MostrarControles(); Verify(menu.controlsPanel.activeSelf,"Controls open");
            if(round==0) Capture("Logs/final-controls.png");
            yield return null;
            menu.MostrarEntidades(); Verify(menu.entitiesPanel.activeSelf,"Mission page opens"); menu.CerrarPaneles();
            menu.IniciarJuego();
            while(SceneManager.GetActiveScene().name!="FinalGame") yield return null;
            yield return null;
            var p=Object.FindFirstObjectByType<SandboxPlayer>();
            var m=p.mission;
            Verify(p.monsters.Length==5 && p.monsters.All(x=>x.Ready),"Five active agents");
            Verify(m.scrap.Length>=5 && m.Collected==0 && RenderSettings.skybox && p.View.isActiveAndEnabled,"Initial mission and sky");
            Verify(p.ambience.clip && p.ambience.loop && p.ambience.ignoreListenerPause && p.ambience.isPlaying, "Continuous ambience");
            Verify(p.breathing.clip && p.breathing.loop && !p.breathing.isPlaying, "Breathing starts silent");
            Verify(p.monsters.Select(x=>x.captureSound).Distinct().Count()==5 && p.monsters.All(x=>x.captureSound), "Five capture sounds");
            var dog=Object.FindFirstObjectByType<EyeLessDogAI>();
            dog.OnHearNoise(dog.transform.position+Vector3.forward*5,false);
            yield return null;
            Verify(dog.CurrentState==EyeLessDogAI.Behaviour.Investigate,"Dog investigates steps");
            dog.OnHearNoise(dog.transform.position+Vector3.forward*5,true);
            yield return null;
            Verify(dog.CurrentState==EyeLessDogAI.Behaviour.Lunge,"Dog lunges at sprint");
            dog.ResetBehaviour();
            var nut=Object.FindFirstObjectByType<NutCrackerAI>();
            nut.ResetBehaviour();
            float until=Time.time+.3f;
            while(Time.time<until) yield return null;
            Verify(nut.CurrentState==NutCrackerAI.Behaviour.Scan,"Nutcracker scans after patrol");
            foreach (var piece in m.scrap)
            {
                var route=new UnityEngine.AI.NavMeshPath();
                Verify(UnityEngine.AI.NavMesh.CalculatePath(m.extractionBase.transform.position,piece.position,UnityEngine.AI.NavMesh.AllAreas,route) &&
                    route.status==UnityEngine.AI.NavMeshPathStatus.PathComplete,"Cabin route to "+piece.name);
            }
            if(round==0)
            {
                Capture("Logs/final-game.png");
                var camera=p.View.transform;
                var rotation=camera.rotation;
                camera.LookAt(GameObject.Find("Cabin footprint").transform);
                Capture("Logs/extraction-cabin.png");
                camera.rotation=rotation;
            }
            yield return null;
            var pause=Object.FindFirstObjectByType<Pausemanager>();
            pause.PauseGame();
            Verify(Time.timeScale==0 && !p.enabled && pause.pausePanel.activeInHierarchy,"Pause");
            pause.ResumeGame(); Verify(Time.timeScale==1 && p.enabled && !pause.pausePanel.activeSelf,"Resume");
            if(round==0)
            {
                var c=p.GetComponent<CharacterController>();
                for(int i=0;i<5;i++)
                {
                    var piece=m.scrap.First(t=>t.gameObject.activeSelf);
                    c.enabled=false; p.transform.position=piece.position; c.enabled=true;
                    yield return null;
                    Verify(m.Collected==i,"Proximity alone does not collect");
                    m.PickUp(p);
                    Verify(m.Collected==i+1 && !piece.gameObject.activeSelf,"Collect scrap");
                }
                Verify(!m.Finished,"Delivery still required");
                c.enabled=false; p.transform.position=m.extractionBase.transform.position; c.enabled=true;
                while(!m.Finished) yield return null;
                Verify(m.Won && m.resultPanel.activeInHierarchy,"Victory screen");
            }
            else
            {
                var attacker = p.monsters[0];
                var controller=p.GetComponent<CharacterController>();
                controller.enabled=false;
                p.transform.position=attacker.transform.position+attacker.transform.forward*1.2f;
                controller.enabled=true;
                Physics.SyncTransforms();
                attacker.Attack(100);
                Verify(p.captureAudio.isPlaying,"Lethal attack plays capture sound");
                Verify(Vector3.Angle(p.View.transform.forward, attacker.transform.position + Vector3.up * attacker.eyeHeight - p.View.transform.position)<1,"Capture camera");
                Verify(m.Finished && !m.Won && m.resultPanel.activeInHierarchy,"Defeat screen");
            }
            double holdUntil=EditorApplication.timeSinceStartup+4.5;
            while(EditorApplication.timeSinceStartup<holdUntil) yield return null;
            Verify(m && m.Finished,"Result waits for player");
            m.resultPanel.GetComponentInChildren<UnityEngine.UI.Button>().onClick.Invoke();
            while(SceneManager.GetActiveScene().name!="MenuScene") yield return null;
            yield return null;
        }
        Verify(true,"Menu restored after both outcomes");
    }
}
