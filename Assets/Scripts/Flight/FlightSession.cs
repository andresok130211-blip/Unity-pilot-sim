using System;
using UnityEngine;
using PilotSimulator.Flight.Aircraft;
namespace PilotSimulator.Flight {
 public enum FlightPhase { Planning, Boarding, TaxiOut, Takeoff, Climb, Cruise, Descent, Approach, Landing, TaxiIn, Completed, Aborted }
 /// <summary>Route and phase state only. Aircraft dynamics are not implemented in this scaffold.</summary>
 public sealed class FlightSession : MonoBehaviour {
  [SerializeField] private AircraftDefinition aircraft;
  [SerializeField] private string departureAirport="SVO";
  [SerializeField] private string arrivalAirport="LED";
  [SerializeField] private FlightPhase phase=FlightPhase.Planning;
  public AircraftDefinition Aircraft=>aircraft;
  public string DepartureAirport=>departureAirport;
  public string ArrivalAirport=>arrivalAirport;
  public FlightPhase Phase=>phase;
  public event Action<FlightPhase> PhaseChanged;
  public bool Configure(AircraftDefinition selected,string departure,string arrival) {
   if(selected==null||string.IsNullOrWhiteSpace(departure)||string.IsNullOrWhiteSpace(arrival)||departure==arrival)return false;
   aircraft=selected; departureAirport=departure.Trim().ToUpperInvariant(); arrivalAirport=arrival.Trim().ToUpperInvariant();
   SetPhase(FlightPhase.Planning); return true;
  }
  public void SetPhase(FlightPhase next){if(phase==next)return;phase=next;PhaseChanged?.Invoke(phase);}
 }
}