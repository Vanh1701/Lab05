using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using Lab05.Models;
using System.Web.Mvc;
using System.Collections.Generic;
using System;

namespace Lab05.Controllers
{
    public class VvaMemberController : Controller
    {
        static List<VvaMemberController> members = new List<VvaMemberController>()
        {
            new VvaMemberController { MemberId = Guid.NewGuid().ToString(), UserName = "tvchung", FullName = "Vũ Việt Anh", Password = "A123@12", Email = "Vanhvu1701@gmail.com" },
            new VvaMemberController { MemberId = Guid.NewGuid().ToString(), UserName = "tvanh",   FullName = "Trần Văn Anh",   Password = "B123@34", Email = "anhtran@gmail.com" },
            new VvaMemberController { MemberId = Guid.NewGuid().ToString(), UserName = "nthao",   FullName = "Nguyễn Thị Thảo", Password = "C123@56", Email = "thaonguyen@gmail.com" },
            new VvaMemberController { MemberId = Guid.NewGuid().ToString(), UserName = "pvnam",   FullName = "Phạm Văn Nam",   Password = "D123@78", Email = "nampham@gmail.com" },
            new VvaMemberController{ MemberId = Guid.NewGuid().ToString(), UserName = "ltmai",   FullName = "Lê Thị Mai",     Password = "E123@90", Email = "maile@gmail.com" }
        };
        private object MemberId;

        public string UserName { get; private set; }
        public string FullName { get; private set; }
        public string Password { get; private set; }
        public string Email { get; private set; }

        public IActionResult Index()
        {
            // scaffolding

            return View(members);
        }
        // Get TvcCreate
        public IActionResult TvcCreate()
        {
            return View();
        }

        // POST TvcCreate
        [HttpPost]
        public IActionResult TvcCreate(VvaMemberController model)
        {
            var member = new VvaMemberController();
            member.MemberId = Guid.NewGuid().ToString();
            member.FullName = model.FullName;
            member.UserName = model.UserName;
            member.Password = model.Password;
            member.Email = model.Email;

            members.Add(member);

            return (IActionResult)RedirectToAction("Index");
        }

        // Get TvcEdit
        [HttpGet]
        public IActionResult VvaEdit(string id)
        {
            var model = members.Where(x => x.MemberId == id).FirstOrDefault();
            return View(model);
        }
        [HttpPost]
        public IActionResult VvaEdit(string id, VvaMemberController model)
        {
            members.Where(x => x.MemberId == id).FirstOrDefault().FullName = model.FullName;
            members.Where(x => x.MemberId == id).FirstOrDefault().UserName = model.UserName;
            members.Where(x => x.MemberId == id).FirstOrDefault().Password = model.Password;
            members.Where(x => x.MemberId == id).FirstOrDefault().Email = model.Email;

            return (IActionResult)RedirectToAction("Index");
        }

        // Details
        [HttpGet]
        public IActionResult VvaDetails(string id)
        {
            var model = members.Where(x => x.MemberId == id).FirstOrDefault();
            return View(model);
        }

        // TvcDelete
        [HttpGet]
        public IActionResult VvaDelete(string id)
        {
            var model = members.Where(x => x.MemberId == id).FirstOrDefault();
            return View(model);
        }
        [HttpPost]
        public IActionResult VvaDelete(string id, VvaMemberController model)
        {
            // Tìm thành viên theo MemberId
            var member = members.FirstOrDefault(m => m.MemberId == id);
            if (member != null)
            {
                members.Remove(member); // Xóa khỏi danh sách
            }
            return (IActionResult)RedirectToAction("Index");
        }
        public IActionResult VvaGetMember()
        {
            var vvaMember = new VvaMemberController();
            vvaMember.MemberId = Guid.NewGuid().ToString();
            vvaMember.UserName = "vvanh";
            vvaMember.FullName = "Vũ Việt Anh";
            vvaMember.Password = "A123@12";
            vvaMember.Email = "vanhvu1701.com";

            ViewBag.tvcMember = vvaMember;

            return View();
        }

        public IActionResult TvcGetMembers()
        {
            return View(members);
        }
    }
}