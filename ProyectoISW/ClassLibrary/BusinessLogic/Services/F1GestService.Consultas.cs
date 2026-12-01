
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // CU8 - Listar sanciones de una carrera
        public IEnumerable<Penalty> GetRacePenalties(int raceId)
        {
            // Comprobar que existe la carrera
            if (!dal.Exists<Race>(raceId))
            {
                throw new ServiceException(
                    "La carrera indicada no existe.");
            }

            // Obtener las sanciones de esa carrera
            var penalties = dal.GetWhere<Penalty>(
                p => p.NotedEvent.Race.Id == raceId
                  && p.Type != PenaltyType.NoFurtherAction
            );

            // Ordenar por instante del evento
            return penalties
                .OrderBy(p => p.NotedEvent.TimeStamp)
                .ToList();
        }
    }
}
