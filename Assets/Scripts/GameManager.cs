// GameManager.cs
using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    public class Team
    {
        public string teamName = "Team";
        public List<Health> tanks = new List<Health>();
        public Camera teamCamera;  // Cámara que seguirá al tanque líder del equipo
    }

    public List<Team> teams = new List<Team>();

    private void Start()
    {
        // Suscribirse a muertes
        for (int i = 0; i < teams.Count; i++)
        {
            Team t = teams[i];
            int count = t.tanks.Count;
            int j = 0;
            while (j < count)
            {
                Health h = t.tanks[j];
                if (h != null) h.OnDeath += OnTankDeath;
                j = j + 1;
            }
        }

        // Inicializar cámaras
        UpdateTeamCamerasTargets();
        SplitScreenUtility.ApplySplit(teams);
    }

    private void OnTankDeath(Health h)
    {
        // Limpia el tanque de su equipo
        for (int i = 0; i < teams.Count; i++)
        {
            Team t = teams[i];
            int idx = t.tanks.IndexOf(h);
            if (idx >= 0)
            {
                t.tanks.RemoveAt(idx);
                break;
            }
        }

        // ¿Queda solo un equipo con tanques?
        int aliveTeams = 0;
        Team aliveRef = null;

        int i2 = 0;
        while (i2 < teams.Count)
        {
            if (teams[i2].tanks.Count > 0)
            {
                aliveTeams = aliveTeams + 1;
                aliveRef = teams[i2];
            }
            i2 = i2 + 1;
        }

        if (aliveTeams <= 1)
        {
            string winner = (aliveRef != null) ? aliveRef.teamName : "Nadie";
            Debug.Log("¡Victoria! Gana: " + winner);
            // Aquí puedes cargar escena, mostrar UI, etc.
        }

        UpdateTeamCamerasTargets();
        SplitScreenUtility.ApplySplit(teams);
    }

    private void UpdateTeamCamerasTargets()
    {
        // Hacer que cada cámara siga el primer tanque vivo de su equipo (si existe)
        for (int i = 0; i < teams.Count; i++)
        {
            Team t = teams[i];
            if (t.teamCamera == null) continue;

            Transform target = null;
            int j = 0;
            while (j < t.tanks.Count)
            {
                if (t.tanks[j] != null)
                {
                    target = t.tanks[j].transform;
                    break;
                }
                j = j + 1;
            }

            TeamFollowCamera tfc = t.teamCamera.GetComponent<TeamFollowCamera>();
            if (tfc == null) tfc = t.teamCamera.gameObject.AddComponent<TeamFollowCamera>();
            tfc.target = target;
        }
    }
}
