using ClassLibrary.Interface;
using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.BuisnessLogic
{
    public class Repo : iRepo
    {
        public readonly AppDb _context;

        public Repo(AppDb context)
        {
            _context = context;
        }

        public List<Event> ViewAllEvents()
        {
            return _context.Events.ToList();
        }

        public Event ViewEventById(int id)
        {
            return _context.Events.Find(id);
        }

        public bool CreateEvent(Event events)
        {
            _context.Events.Add(events);
            return _context.SaveChanges() > 0;
        }

        public bool UpdateEvent(Event events)
        {
            var existing = _context.Events.Find(events.EventId);

            if (existing != null)
            {
                existing.Name = events.Name;
                existing.Date = events.Date;
                existing.Location = events.Location;
                existing.Type = events.Type;
                existing.Budget = events.Budget;

                return _context.SaveChanges() > 0;
            }

            return false;
        }
    }
}
