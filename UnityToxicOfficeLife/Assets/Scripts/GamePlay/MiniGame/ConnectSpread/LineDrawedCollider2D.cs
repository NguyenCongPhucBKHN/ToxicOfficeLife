namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.ConnectSpread
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class LineDrawedCollider2D : MonoBehaviour
    {

        public EdgeCollider2D edgeCollider2D;

        public void InitPoint(Vector2 startPos)
        {
            Vector2[] points = new Vector2[2];
            points[0] = startPos;
            points[1] = startPos;
            
            this.edgeCollider2D.points = points;
            
        }

        public void AddPoint(Vector2 newPoint)
        {
            Vector2[] points = this.edgeCollider2D.points;

            List<Vector2> newPoints = points.ToList();

            newPoints.Add(newPoint);

            this.edgeCollider2D.points = newPoints.ToArray();
        }

        public void ResetPoint()
        {
            this.edgeCollider2D.points = new Vector2[0];
        }
    }
}