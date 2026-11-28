using Microsoft.AspNetCore.Mvc;
using Restaurant.BLL.Repository;
using Restaurant.DAL.Models;

namespace Restaurant.PL.Controllers
{
    public class OrderController : Controller
    {

        private OrderRepository _orderRepsitory;
        private MenuRepository _menuRepository;
        private OrderDetailRepository _orderDetailRepository;


        public OrderController(OrderRepository orderRepository, MenuRepository menuRepository, OrderDetailRepository orderDetailRepository  )
        {
            _orderRepsitory = orderRepository;
            _menuRepository = menuRepository;
            this._orderDetailRepository = orderDetailRepository;
        }

        public IActionResult Index()
        {
            var orders = _orderRepsitory.GetAll();
            return View(orders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var products = _menuRepository.GetAll();

            ViewBag.Products = products;

            return View();
        }
            [HttpPost]
            public IActionResult Create(Order order)
            {
            order.OrderDate=DateTime.Now;
                _orderRepsitory.Add(order);

                return RedirectToAction("AddProducts", new { id = order.Id });
            }

            [HttpGet]
        public IActionResult Delete(int id)
        {
            var order = _orderRepsitory.GetById(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
        [HttpPost]
        public IActionResult Delete(Order order)
        {
            order = _orderRepsitory.GetById(order.Id);
            _orderRepsitory.Delete(order);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var order = _orderRepsitory.GetById(Id);
            if (order == null)
            {
                return NotFound();
            }
            return RedirectToAction("AddProducts", new { id = order.Id });
        }

        [HttpPost]
        public IActionResult Edit(Order order)
        {
            _orderRepsitory.Update(order);

            if (order == null)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int Id)
        {
            var Order = _orderRepsitory.GetById(Id);
            if (Order == null)
            {
                return NotFound();
            }
            return View(Order);
        }
        [HttpGet]
        public IActionResult AddProducts(int id)
        {
            var products = _menuRepository.GetAll();

            ViewBag.OrderId = id;

            return View(products);
        }
        [HttpPost]
        public IActionResult AddProducts(int orderId, List<int> ProductIds, List<int> Quantities)
        {
            for (int i = 0; i < ProductIds.Count; i++)
            {
                if (Quantities[i] > 0)
                {
                    OrderDetail orderDetail = new OrderDetail()
                    {
                        OrderID = orderId,
                        ProductID = ProductIds[i],
                        Quantity = Quantities[i]
                    };

                    _orderDetailRepository.Add(orderDetail);
                }
            }

            return RedirectToAction("Details", new { id = orderId });
        }
        [HttpPost]
        public IActionResult ConfirmOrder(int id)
        {
          

            return RedirectToAction("Index");
        }

    }
}




