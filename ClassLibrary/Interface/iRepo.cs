using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Interface
{
    public interface iRepo
    {
        List<Event> ViewAllEvents();
        Event ViewEventById(int id);
        bool CreateEvent(Event events);
        bool UpdateEvent(Event events);
    }
}
