using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using System.Text.Json;

public class PaymentController : Controller
{
    private readonly IConfiguration _config;

    public PaymentController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult CreateOrder()
    {
        var key = _config["Razorpay:Key"];
        var secret = _config["Razorpay:Secret"];

        RazorpayClient client = new RazorpayClient(key, secret);

        Dictionary<string, object> options = new Dictionary<string, object>();
        options.Add("amount", 50000); // 500 INR
        options.Add("currency", "INR");
        options.Add("receipt", "order_rcptid_11");

        Order order = client.Order.Create(options);

        return Json(order.Attributes);
    }

    [HttpPost]
    public IActionResult VerifyPayment([FromBody] dynamic data)
    {
        string orderId = data.razorpay_order_id;
        string paymentId = data.razorpay_payment_id;
        string signature = data.razorpay_signature;

        Dictionary<string, string> attributes = new Dictionary<string, string>();
        attributes.Add("razorpay_order_id", orderId);
        attributes.Add("razorpay_payment_id", paymentId);
        attributes.Add("razorpay_signature", signature);

        Razorpay.Api.Utils.verifyPaymentSignature(attributes);

        return Ok("Payment Verified Successfully ✅");
    }
}

