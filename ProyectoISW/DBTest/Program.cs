
﻿using F1Gest.Entities;
using F1Gest.Persistence;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1Gest.Services;

namespace _3_DBTest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                new Program();
            }
            catch (Exception e)
            {
                printError(e);
            }
            Console.WriteLine("\nPulse una tecla para salir");
            Console.ReadLine();
        }

        static void printError(Exception e)
        {
            while (e != null)
            {
                if (e is DbEntityValidationException)
                {
                    DbEntityValidationException dbe = (DbEntityValidationException)e;

                    foreach (var eve in dbe.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"",
                                ve.PropertyName,
                                eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName),
                                ve.ErrorMessage);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: " + e.Message);
                }
                e = e.InnerException;
            }
        }

        Program()
        {
            IDAL dal = new EntityFrameworkDAL(new F1GestDbContext());

            CreateSampleDB(dal);
            PrintSampleDB(dal);

            // PRUEBA CU8 - Listado de sanciones
            F1GestService service = new F1GestService(dal);

            Race race = dal.GetAll<Race>()
                .FirstOrDefault(r => r.Circuit.Name == "Albert Park");

            if (race == null)
            {
                throw new Exception("No se encontró la carrera.");
            }

            var penalties = service.GetRacePenalties(race.Id).ToList();

            Console.WriteLine("\n=== PRUEBA CU8 ===");
            Console.WriteLine("Número de sanciones: " + penalties.Count);

            foreach (Penalty p in penalties)
            {
                Console.WriteLine("Piloto: " +
                    p.Participation.Contract.Driver.Code);
                Console.WriteLine("Vuelta: " + p.NotedEvent.Lap);
                Console.WriteLine("Descripción: " +
                    p.NotedEvent.Description);
                Console.WriteLine("Tipo: " + p.Type);
                Console.WriteLine("Cumplida: " + p.ServedDuringRace);
                Console.WriteLine("Instante: " +
                    p.NotedEvent.TimeStamp);
                Console.WriteLine("Aplicación: " +
                    p.Application);
            }


            // PRUEBA 2: Carrera sin sanciones
            Console.WriteLine("\n=== CU8: CARRERA SIN SANCIONES ===");

            Race shanghai = dal.GetAll<Race>()
                .FirstOrDefault(r => r.Circuit.Name == "Shanghai");

            if (shanghai == null)
                throw new Exception("No existe la carrera de Shanghai.");

            var sinSanciones = service.GetRacePenalties(shanghai.Id).ToList();

            Console.WriteLine("Sanciones: " + sinSanciones.Count);
            Console.WriteLine(sinSanciones.Count == 0 ? "OK" : "FALLO");


            // PRUEBA 3: Carrera inexistente
            Console.WriteLine("\n=== CU8: CARRERA INEXISTENTE ===");

            try
            {
                service.GetRacePenalties(-1).ToList();
                Console.WriteLine("FALLO: No se lanzó la excepción.");
            }
            catch (ServiceException ex)
            {
                Console.WriteLine("OK: " + ex.Message);
            }


            Console.WriteLine("\n=== CU8: ORDEN CRONOLOGICO ===");

            // Utilizamos la participación existente de Verstappen
            Participation piloto = penalties.First().Participation;

            // Creamos primero una sanción a las 15:40
            Noted eventoTarde = new Noted(
                "Incidente en vuelta 20",
                20,
                new DateTime(2026, 3, 8, 15, 40, 0),
                IncidentType.Collision,
                race);

            eventoTarde.AddParticipant(piloto);
            dal.Insert<Noted>(eventoTarde);
            dal.Commit();

            Penalty sancionTarde = new Penalty(
                PenaltyApplication.Driver,
                PenaltyType.TenSeconds,
                eventoTarde,
                piloto);

            dal.Insert<Penalty>(sancionTarde);
            dal.Commit();

            // Después creamos una sanción anterior, a las 15:10
            Noted eventoTemprano = new Noted(
                "Incidente en vuelta 5",
                5,
                new DateTime(2026, 3, 8, 15, 10, 0),
                IncidentType.OffTrack,
                race);

            eventoTemprano.AddParticipant(piloto);
            dal.Insert<Noted>(eventoTemprano);
            dal.Commit();

            Penalty sancionTemprana = new Penalty(
                PenaltyApplication.Driver,
                PenaltyType.FiveSeconds,
                eventoTemprano,
                piloto);

            dal.Insert<Penalty>(sancionTemprana);
            dal.Commit();

            // Consultamos mediante nuestro CU8
            var resultado = service.GetRacePenalties(race.Id).ToList();

            foreach (Penalty p in resultado)
            {
                Console.WriteLine(
                    p.NotedEvent.TimeStamp.ToString("HH:mm") +
                    " - " + p.NotedEvent.Description);
            }

            // Comprobamos cantidad y orden
            bool ordenCorrecto =
                resultado.Count == 3 &&
                resultado[0].NotedEvent.TimeStamp.Hour == 15 &&
                resultado[0].NotedEvent.TimeStamp.Minute == 10 &&
                resultado[1].NotedEvent.TimeStamp.Minute == 24 &&
                resultado[2].NotedEvent.TimeStamp.Minute == 40;

            Console.WriteLine(ordenCorrecto
                ? "OK: Sanciones ordenadas correctamente"
                : "FALLO: Orden o cantidad incorrectos");



            Console.WriteLine("\n=== CU8: SIN ACCION SANCIONADORA ===");

            Noted eventoSinCastigo = new Noted(
                "Incidente sin sancion",
                25,
                new DateTime(2026, 3, 8, 15, 50, 0),
                IncidentType.Collision,
                race);

            eventoSinCastigo.AddParticipant(piloto);
            dal.Insert<Noted>(eventoSinCastigo);
            dal.Commit();

            Penalty sinCastigo = new Penalty(
                PenaltyApplication.None,
                PenaltyType.NoFurtherAction,
                eventoSinCastigo,
                piloto);

            dal.Insert<Penalty>(sinCastigo);
            dal.Commit();

            var sancionesFinales = service.GetRacePenalties(race.Id).ToList();

            Console.WriteLine("Sanciones encontradas: " +
                sancionesFinales.Count);

            Console.WriteLine(sancionesFinales.Count == 3
                ? "OK: NoFurtherAction excluido correctamente"
                : "FALLO: Se han incluido eventos sin sancion");

        }


        private void CreateSampleDB(IDAL dal)
        {

            dal.RemoveAllData();

            Console.WriteLine("CREANDO LOS DATOS Y ALMACENANDOLOS EN LA BD");
            Console.WriteLine("===========================================");

            Console.WriteLine("\n// CREACIÓN DE UN CAMPEONATO");

            F1Championship f12026 = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            dal.Insert<F1Championship>(f12026);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CIRCUITO");
            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            dal.Insert<Circuit>(cAlbert);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CARRERA");
            Race rAlbert = new Race(new DateTime(2026, 3, 8), 58, f12026, cAlbert);
            dal.Insert<Race>(rAlbert);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL CIRCUITO DE SHANGHÁI");
            Circuit cShanghai = new Circuit("China", 5.451, "Shanghai");
            dal.Insert<Circuit>(cShanghai);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE LA CARRERA DE SHANGHÁI");
            Race rShanghai = new Race(new DateTime(2026, 3, 15), 56, f12026, cShanghai);
            dal.Insert<Race>(rShanghai);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL EQUIPO RED BULL RACING");
            Team redBull = new Team("Milton Keynes", "Red Bull Racing", "Responsable del equipo");
            dal.Insert<Team>(redBull);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL PILOTO MAX VERSTAPPEN");
            Driver verstappen = new Driver("VER", "Max Verstappen", "Neerlandesa", 3);
            dal.Insert<Driver>(verstappen);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL CONTRATO COMO PILOTO PRINCIPAL");
            Contract contrato = new Contract(
                new DateTime(2026, 12, 31),
                DriverRole.Main,
                new DateTime(2026, 1, 1),
                verstappen,
                redBull);
            dal.Insert<Contract>(contrato);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE LA PARTICIPACIÓN EN ALBERT PARK");
            Participation participacion = new Participation(contrato, rAlbert);
            dal.Insert<Participation>(participacion);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL EVENTO DE INICIO DE CARRERA");
            Event inicio = new Event(
                "Inicio de carrera",
                0,
                new DateTime(2026, 3, 8, 15, 0, 0),
                rAlbert);
            inicio.AddParticipant(participacion);
            dal.Insert<Event>(inicio);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL EVENTO DE PASO POR META");
            Event pasoPorMeta = new Event(
                "Paso por meta",
                1,
                new DateTime(2026, 3, 8, 15, 2, 0),
                rAlbert);
            pasoPorMeta.AddParticipant(participacion);
            dal.Insert<Event>(pasoPorMeta);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DEL EVENTO ANOTADO: SALIDA DE PISTA");
            Noted salidaDePista = new Noted(
                "Salida de pista de Max Verstappen",
                12,
                new DateTime(2026, 3, 8, 15, 24, 0),
                IncidentType.OffTrack,
                rAlbert);
            salidaDePista.AddParticipant(participacion);
            dal.Insert<Noted>(salidaDePista);
            dal.Commit();

            Console.WriteLine("\n// INVESTIGACIÓN DEL EVENTO ANOTADO");
            salidaDePista.Investigated = UnderInvestigation.Yes;
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE LA PENALIZACIÓN DE CINCO SEGUNDOS");
            Penalty penalizacion = new Penalty(
                PenaltyApplication.Driver,
                PenaltyType.FiveSeconds,
                salidaDePista,
                participacion);
            dal.Insert<Penalty>(penalizacion);
            dal.Commit();

            Console.WriteLine("\n// PENALIZACIÓN CUMPLIDA DURANTE LA CARRERA");
            penalizacion.ServedDuringRace = true;
            dal.Commit();

            //
            // Populate here the rest of the database
            //
            // To do: Add more data to the database as requested

        }


        private void PrintSampleDB(IDAL dal)
        {
            Console.WriteLine("\n\nMOSTRANDO LOS DATOS DE LA BD");
            Console.WriteLine("============================\n");

            F1Championship f12026 = dal.GetAll<F1Championship>().FirstOrDefault();
            Console.WriteLine("Campeonato: " + f12026.Year + " - " + f12026.Regulation);

            Console.WriteLine("\nCarreras:");
            foreach (Race r in f12026.Races)
            {
                Console.WriteLine("   Race number: " + r.Id + " Circuit: " + r.Circuit.Name + " in " + r.Circuit.Country + " on " + r.Date);
                foreach (Participation p in r.Participations)
                {
                    Console.WriteLine("      Participation: " + p.Contract.Driver.Code + " in team " + p.Contract.Team.Name);
                    foreach (Event e in p.Events)
                    {
                        Console.WriteLine("         Event: " + e.Description + " at lap " + e.Lap + " on " + e.TimeStamp);
                        if (e is Noted)
                        {
                            Noted ne = (Noted)e;
                            Console.WriteLine("          IncidentType: " + ne.IncidentType);
                            foreach (Participation p2 in ne.InvolvedParticipants)
                            {
                                Console.WriteLine("               Involved participant: " + p2.Contract.Driver.Code);
                            }
                            if (ne.Investigated == UnderInvestigation.NotNecessary)
                                Console.WriteLine("            This event is not under investigation");
                            if (ne.Investigated == UnderInvestigation.Yes)
                                Console.WriteLine("            This event has been investigated");
                            if (ne.Penalty != null)
                            {
                                Penalty pen = ne.Penalty;
                                Console.WriteLine("               Penalty: " + pen.Type + " applied to " + pen.Participation.Contract.Driver.Code + " ServedDuringRace: " + pen.ServedDuringRace);

                            }
                        }
                    }

                }
            }
        }
    }

>>>>>>> 917eb1e0377f9b3a178b1081978b81bc6caf427a
}
