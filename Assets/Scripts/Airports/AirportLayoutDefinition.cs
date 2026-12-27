using System;
using System.Collections.Generic;
using UnityEngine;

namespace PilotSimulator.Airports {
    /// <summary>
    /// Unity-side data container for airport geometry imported from the original
    /// OpenStreetMap-derived Godot datasets. Coordinates remain geographic until
    /// a scene-specific projection converts them to local metres.
    /// </summary>
    [CreateAssetMenu(fileName = "AirportLayout", menuName = "Pilot Simulator/Airport Layout")]
    public sealed class AirportLayoutDefinition : ScriptableObject {
        [Header("Airport identity")]
        public string icaoCode;
        public string airportName;
        public string sourceRetrievedDate;
        public string sourceTimestamp;
        [Tooltip("Automatically computed midpoint of imported airport geometry")] public double defaultOriginLongitude;
        [Tooltip("Automatically computed midpoint of imported airport geometry")] public double defaultOriginLatitude;

        [Header("Offline geometry")]
        public List<AirportPath> taxiways = new List<AirportPath>();
        public List<AirportPath> taxilanes = new List<AirportPath>();
        public List<AirportPolygon> aprons = new List<AirportPolygon>();
        public List<AirportPolygon> terminals = new List<AirportPolygon>();
        public List<AirportPolygon> hangars = new List<AirportPolygon>();
        public List<AirportPath> parking = new List<AirportPath>();
        public List<AirportRunway> runways = new List<AirportRunway>();
        public List<AirportNamedPoint> gates = new List<AirportNamedPoint>();
        public List<AirportNamedPoint> holdingPoints = new List<AirportNamedPoint>();
        public List<AirportNamedPoint> windsocks = new List<AirportNamedPoint>();

        [TextArea(2, 5)] public string attributionAndNotes;
    }

    [Serializable]
    public sealed class AirportPath {
        public string label;
        public float widthMetres;
        public string surface;
        public List<GeoCoordinate> points = new List<GeoCoordinate>();
    }

    [Serializable]
    public sealed class AirportPolygon {
        public string label;
        public float heightMetres;
        public List<GeoCoordinate> outline = new List<GeoCoordinate>();
    }


    [Serializable]
    public sealed class AirportRunway {
        public string designation;
        public float lengthMetres;
        public float widthMetres;
        public string surface;
        public GeoCoordinate threshold1;
        public float threshold1HeadingDegrees;
        public GeoCoordinate threshold2;
        public float threshold2HeadingDegrees;
    }

    [Serializable]
    public sealed class AirportNamedPoint {
        public string label;
        public GeoCoordinate position;
    }

    [Serializable]
    public struct GeoCoordinate {
        [Tooltip("Longitude in decimal degrees")] public double longitude;
        [Tooltip("Latitude in decimal degrees")] public double latitude;

        public GeoCoordinate(double longitude, double latitude) {
            this.longitude = longitude;
            this.latitude = latitude;
        }
    }
}