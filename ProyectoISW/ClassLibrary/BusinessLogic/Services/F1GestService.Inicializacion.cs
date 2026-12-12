
using System;
using System.Linq;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        public void Commit()
        {
            dal.Commit();
        }

        public void DBInitialization()
        {
            RemoveAllData();

            // CAMPEONATO
            F1Championship f12026 = new F1Championship(
                "https://www.fia.com/regulation/category/110", 2026);
            SaveF1Championship(f12026);

            // CIRCUITOS
            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            SaveCircuit(cAlbert);

            Circuit cShanghai = new Circuit("China", 5.451, "Shanghai");
            SaveCircuit(cShanghai);

            Circuit cCatalunya = new Circuit("España", 4.627, "Catalunya");
            SaveCircuit(cCatalunya);

            Circuit cLasVegas = new Circuit("EE.UU.", 3.650, "Las Vegas");
            SaveCircuit(cLasVegas);

            Circuit cLosail = new Circuit("Catar", 5.380, "Losail");
            SaveCircuit(cLosail);

            Circuit cYas = new Circuit("Abu Dabi", 5.554, "Yas Marina");
            SaveCircuit(cYas);

            // CARRERAS
            SaveRace(new Race(
                new DateTime(2026, 3, 8), 58, f12026, cAlbert));

            SaveRace(new Race(
                new DateTime(2026, 3, 15), 56, f12026, cShanghai));

            SaveRace(new Race(
                new DateTime(2026, 11, 22), 50, f12026, cLasVegas));

            SaveRace(new Race(
                new DateTime(2026, 11, 29), 57, f12026, cLosail));

            SaveRace(new Race(
                new DateTime(2026, 12, 6), 58, f12026, cYas));

            // Carreras de prueba
            SaveRace(new Race(
                new DateTime(2027, 2, 21), 66, f12026, cCatalunya));

            SaveRace(new Race(
                new DateTime(2027, 2, 28), 66, f12026, cCatalunya));

            // EQUIPOS
            SaveTeam(new Team(
                "Milton Key, Reino Unido",
                "Oracle Red Bull Racing", "Laurent Mekies"));

            SaveTeam(new Team(
                "Silverstone, Reino Unido",
                "Aston Martin Aramco Formula One", "Adrian Newey"));

            SaveTeam(new Team(
                "Maranello, Italia",
                "Scuderia Ferrari HP", "Fred Vasseur"));

            SaveTeam(new Team(
                "Brakley, Reino Unido",
                "Mercedes-AMG Petronas Formula One", "Toto Wolf"));
        }

        private void SaveF1Championship(F1Championship championship)
        {
            if (dal.GetById<F1Championship>(championship.Year) == null)
            {
                dal.Insert<F1Championship>(championship);
                dal.Commit();
            }
            else
                throw new ServiceException("F1Championship already exists");
        }

        private void SaveCircuit(Circuit circuit)
        {
            if (dal.GetById<Circuit>(circuit.Name) == null)
            {
                dal.Insert<Circuit>(circuit);
                dal.Commit();
            }
            else
                throw new ServiceException(
                    "Circuit with Name " + circuit.Name + " already exists");
        }

        private void SaveRace(Race race)
        {
            if (!dal.GetWhere<Race>(x => x.Date == race.Date).Any())
            {
                dal.Insert<Race>(race);
                dal.Commit();
            }
            else
                throw new ServiceException(
                    "There is already a race on date " + race.Date);
        }

        private void SaveTeam(Team team)
        {
            if (dal.GetById<Team>(team.Name) == null)
            {
                dal.Insert<Team>(team);
                dal.Commit();
            }
            else
                throw new ServiceException(
                    "Team with Name " + team.Name + " already exists");
        }
    }
}
