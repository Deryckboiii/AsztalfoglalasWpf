using System;
using System.Collections.Generic;
using System.Text;
using AsztalfoglalasWpf.Models;

namespace AsztalfoglalasWpf.Services
{
    public class DataService
    {
        public List<Map> Maps { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();

        public DataService()
        {
            LoadDefaultMaps();
        }

        private void LoadDefaultMaps()
        {
            Maps.Add(new Map
            {
                Id = 1,
                Name = "Földszint",
                Tables = new List<TableModel>
                {
                    new TableModel { Id = 1, Name = "Asztal 1", Seats = 4, X = 50, Y = 50 },
                    new TableModel { Id = 2, Name = "Asztal 2", Seats = 2, X = 200, Y = 50 }
                }
            });

            Maps.Add(new Map
            {
                Id = 2,
                Name = "Emelet",
                Tables = new List<TableModel>
                {
                    new TableModel { Id = 3, Name = "Asztal 3", Seats = 6, X = 100, Y = 150 }
                }
            });

            Maps.Add(new Map
            {
                Id = 3,
                Name = "Kinti",
                Tables = new List<TableModel>
                {
                    new TableModel { Id = 4, Name = "Asztal 4", Seats = 6, X = 100, Y = 150 }
                }
            });
        }

        public Reservation? GetReservationForTable(int tableId)
            => Reservations.FirstOrDefault(r => r.TableId == tableId);

        public void SaveReservation(Reservation r)
        {
            var existing = Reservations.FirstOrDefault(x => x.Id == r.Id);
            if (existing == null)
            {
                r.Id = Reservations.Count + 1;
                Reservations.Add(r);
            }
            else
            {
                existing.CustomerName = r.CustomerName;
                existing.People = r.People;
                existing.Time = r.Time;
            }
        }

        public void DeleteReservation(int tableId)
        {
            Reservations.RemoveAll(r => r.TableId == tableId);
        }
    }
}

