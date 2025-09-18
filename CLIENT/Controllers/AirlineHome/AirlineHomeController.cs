
﻿using CLIENT.DTO;
using CLIENT.DTO.FlightBooking;
using CLIENT.Models;
using CLIENT.Services;
using CLIENT.Services.Admin;
using CLIENT.Services.AirlineHome;
using CLIENT.Services.FlightBooking;
using CLIENT.Services.Refund;
using CLIENT.Services.User;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Security.Claims;

namespace CLIENT.Controllers.Home
{
    public class AirlineHomeController : Controller
    {

        readonly IAirlineHomeService service;
        readonly IRefundService refundservice;
        readonly IUserService uservice;
        readonly PaypalClient paypalclient;

        public AirlineHomeController(IAirlineHomeService service, IRefundService refundservice, IUserService uservice, PaypalClient paypalclient)
        {
            this.service = service;
            this.refundservice = refundservice;
            this.uservice = uservice;
            this.paypalclient = paypalclient;
        }

        public async Task<IActionResult> Index()
        {
            List<AirportModel> lDeparture = await service.GetDeparture();
            List<AirportModel> lArrival = await service.GetArrival();

            ViewBag.listDeparture = lDeparture.Select(item => item.Name).ToList();
            ViewBag.listArrival = lArrival.Select(item => item.Name).ToList();

            ViewBag.mainLogo = "logoMain";
            ViewBag.imgSlide1 = "imgSlide1.png";

            ViewBag.lableSlide1 = "Fly high, fly far, with surprising prices!";
            ViewBag.contentSlide1 = "Flight tickets, wonderful journeys, just one click away!";

            ViewBag.imgSlide2 = "imgSlide2.png";
            ViewBag.lableSlide2 = "Open the door to every destination!";
            ViewBag.contentSlide2 = "Fly away, make your dreams come true!";

            ViewBag.imgSlide3 = "imgSlide3.png";
            ViewBag.lableSlide3 = "Dream flights, fares within reach!";
            ViewBag.contentSlide3 = "Conquer the sky with unbeatable fares!";

            // PlaningSession
            ViewBag.Planing1 = new
            {
                Image = "Dubai.png",
                Title = "Dubai",
                Time = 3
            };
            ViewBag.Planing2 = new
            {
                Image = "Mandives.png",
                Title = "Mandives",
                Time = 10
            };

            // RoutesSection
            ViewBag.Route1 = new
            {
                Image = "Paris.png",
                Title = "Ho Chi Minh - Paris",
                Top = 1,
                Price = 899
            };

            ViewBag.Route2 = new
            {
                Image = "Bangkok.png",
                Title = "London - Bangkok",
                Top = 2,
                Price = 799
            };

            ViewBag.Route3 = new
            {
                Image = "Sydney.png",
                Title = "Da Nang - Sydney",
                Top = 3,
                Price = 539
            };

            // OfferSection
            ViewBag.imgOffer = "offerbanner.png";
            return View();
        }


        public IActionResult About()
        {
            return View();
        }
      
        public async Task<IActionResult> Checkin()
        {

            var checkins = await uservice.getCheckins();
            return View(checkins);

        }
        
        public async Task<IActionResult> Booking()
        {
            List<AirportModel> lDeparture = await service.GetDeparture();
            List<AirportModel> lArrival = await service.GetArrival();
            ViewBag.listDeparture = lDeparture.Select(item => item.Name).ToList();
            ViewBag.listArrival = lArrival.Select(item => item.Name).ToList();
            return View();
        }

        public IActionResult Travel()
        {
            return View();
        }

        public IActionResult SearchFlight()
        {
            TempData.Keep("CheckinInfo");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CheckinTab(CheckinDTO dto)
        {
            var response = await service.GetCheckinFlight(dto);
            TempData["CheckinInfo"] = response;
            return View("SearchFlight",response);
        }
        

        public IActionResult FlightStatus()
        {
            TempData.Keep("TicketInfo");
            return View();
        }

        public IActionResult FlightStatusTab()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FlightStatusTab(FlightStatusDTO dto)
        {
            var response = await service.GetTicketInfo(dto);
            Console.WriteLine(response);
            TempData["TicketInfo"] = response;
            return View("FlightStatus", response);
        }


        [HttpPost]
        public async Task<IActionResult> Refund(int ticketId)
        {
            var emailClaim = User?.FindFirst(ClaimTypes.Email);
            Console.WriteLine($"Email: {emailClaim.Value}");
            var gettransaction = await refundservice.GetTransaction(ticketId);
            decimal totalAmount = (decimal)gettransaction.Total;
            decimal refundAmount = Math.Round(totalAmount * 0.7m, 2);
            if (gettransaction == null)
            {
                return NotFound();
            }
            var refund = await paypalclient.RefundOrder(gettransaction.CaptureId, refundAmount.ToString(), "USD");

            if (refund != null)
            {
                var updatedTotal = totalAmount - refundAmount;
                var response = await refundservice.Refund(gettransaction.TicketId, "Refunded", (float)updatedTotal, emailClaim.Value, refundAmount);

            }
            return RedirectToAction("Index", "AirlineHome");
        }
    }
}


