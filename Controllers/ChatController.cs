using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ChatBot.Controllers
{
    public class ChatController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        // Handles chatbot replies
        [HttpPost]
        public JsonResult GetResponse(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return Json(new { reply = "Please type something 😊" });

            // Convert message to lowercase for case-insensitive matching
            string input = userMessage.ToLower();

            // ✅ Step 1: Define your questions and answers
            var qaPairs = new Dictionary<string, string>
            {
                { "hello", "Hi there! How can I help you today?" },
                { "what is your name", "I'm your virtual assistant bot." },
                { "how are you", "I'm doing great! Thanks for asking 😊" },
                { "what is asp.net mvc", "ASP.NET MVC is a framework for building web apps using Model-View-Controller pattern." },
                { "who developed you", "I was developed by Abhishek as part of an MVC chatbot project." },
                { "bye", "Goodbye! Have a great day! 👋" }
            };

            // ✅ Step 2: Try to find a matching question
            string botReply = qaPairs
                .Where(q => input.Contains(q.Key)) // check if input has the question text
                .Select(q => q.Value)
                .FirstOrDefault();

            // ✅ Step 3: If no match found, default reply
            if (botReply == null)
                botReply = "Sorry, I don’t understand that. Try asking about ASP.NET MVC or say hello!";

            return Json(new { reply = botReply });
        }
    }
}