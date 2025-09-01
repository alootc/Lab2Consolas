// SplitScreenUtility.cs
using UnityEngine;
using System.Collections.Generic;

public static class SplitScreenUtility
{
    // Divide la pantalla según cantidad de equipos y cámaras asignadas
    public static void ApplySplit(List<GameManager.Team> teams)
    {
        // Recolecta cámaras válidas
        List<Camera> cams = new List<Camera>();
        int i = 0;
        while (i < teams.Count)
        {
            if (teams[i] != null && teams[i].teamCamera != null)
            {
                cams.Add(teams[i].teamCamera);
            }
            i = i + 1;
        }

        int n = cams.Count;
        if (n == 0) return;

        if (n == 1)
        {
            cams[0].rect = new Rect(0, 0, 1, 1);
            return;
        }

        if (n == 2)
        {
            // Por defecto: split vertical (cada uno ocupa mitad de ancho)
            cams[0].rect = new Rect(0, 0, 0.5f, 1f);
            cams[1].rect = new Rect(0.5f, 0, 0.5f, 1f);
            return;
        }

        if (n == 3)
        {
            // 2 arriba, 1 abajo
            cams[0].rect = new Rect(0, 0.5f, 0.5f, 0.5f);
            cams[1].rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
            cams[2].rect = new Rect(0, 0, 1f, 0.5f);
            return;
        }

        // n >= 4  -> cuadrícula 2x2 para los primeros 4
        cams[0].rect = new Rect(0, 0.5f, 0.5f, 0.5f);
        cams[1].rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
        cams[2].rect = new Rect(0, 0, 0.5f, 0.5f);
        cams[3].rect = new Rect(0.5f, 0, 0.5f, 0.5f);

        // Si hay más de 4, puedes extender esta lógica.
    }
}
