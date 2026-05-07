using ClassLibrary.Interface;
using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanningApp.Controllers
{
    public class EventController : Controller
    {
        public readonly iRepo _repo;

        public EventController(iRepo repo)
        {
            _repo = repo;
        }

        public IActionResult GetEventList()
        {
            var events = _repo.ViewAllEvents();
            return View(events);
        }

        public IActionResult CreateEvent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateEvent(Event model)
        {
            if (ModelState.IsValid)
            {
                _repo.CreateEvent(model);

                return RedirectToAction("GetEventList");
            }

            return View(model);
        }

        public IActionResult EditEvent(int id)
        {
            var data = _repo.ViewEventById(id);

            return View(new Event
            {
                EventId = data.EventId,
                Name = data.Name,
                Date = data.Date,
                Location = data.Location,
                Type = data.Type,
                Budget = data.Budget
            });
        }

        [HttpPost]
        public IActionResult Edit(Event model)
        {
            _repo.UpdateEvent(model);

            return RedirectToAction("GetEventList");
        }
    }
}
