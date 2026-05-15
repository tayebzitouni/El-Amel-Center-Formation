using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace El_Amel_Center_Formation.Helpers
{

    [ClassInterface(ClassInterfaceType.AutoDual)]
    public class WebViewBackend
    {
        private readonly EventService _eventService;

        public WebViewBackend(EventService eventService)
        {
            _eventService = eventService;
        }

        // Called by JS to get all events
        public string GetAllEvents()
        {
            var events = _eventService.GetAllEventsAsync().GetAwaiter().GetResult();
            return JsonConvert.SerializeObject(events);
        }

        // Called by JS to save a new event
        public void SaveEvent(string eventJson)
        {
            var ev = JsonConvert.DeserializeObject<EventCreateDto>(eventJson);
            if (ev != null)
            {
                _eventService.AddAsync(ev).GetAwaiter().GetResult();
            }
        }

        // Called by JS to delete an event
        public void DeleteEvent(int eventId)
        {
            _eventService.DeleteAsync(eventId).GetAwaiter().GetResult();
        }

    }
}