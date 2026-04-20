using Microsoft.AspNetCore.Mvc;

namespace Hajj.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublicController : ControllerBase
{
    [HttpGet("info")]
    public IActionResult GetCompanyInfo()
    {
        return Ok(new
        {
            companyName = "الرحاب الطاهرة لخدمات الحجاج",
            description = "نحن نقدم أفخم خدمات إدارة ضيوف الرحمن بأعلى معايير الجودة والأمان.",
            features = new[]
            {
                "تتبع جغرافي مستمر للحجاج",
                "نظام تنبيهات SOS فوري",
                "إدارة طبية متكاملة",
                "دعم فني على مدار الساعة"
            },
            contactPhone = "+966 500 000 000"
        });
    }
}
