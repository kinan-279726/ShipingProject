using Azure.Core;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ShipmentController : ControllerBase
    {
        IUsersSender _usersSender;
        IUsersReceiver _usersReceiver;
        IShipment _shipment;

        public ShipmentController(IUsersReceiver usersReceiver, IShipment shipment  , IUsersSender usersSender)
        {
            _usersSender = usersSender;
            _usersReceiver = usersReceiver;
            _shipment = shipment;
        }

        [HttpPost("sender")]
        public IActionResult Sender(UsersSenderDto user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            user.CityId = Guid.Parse("FD6EB390-3B96-4B03-82C8-F0875FF98F9F");
            _usersSender.AddSender(user);

            return Ok(Redirect("Receiver" ));
        }
        [HttpPost("receiver")]
        public IActionResult Receiver(UsersReceiverDto user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            user.CityId = Guid.Parse("FD6EB390-3B96-4B03-82C8-F0875FF98F9F");
            _usersReceiver.AddReceiver(user);

            return Ok();
        }

        [HttpPost("shipment")]
        public async Task<IActionResult> Shipment(ShipmentDto shipment)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                await _shipment.AddShipment(shipment);
                return Ok();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
           
        }
        [HttpPost("GetShipment")]
        public async Task<ActionResult<List<ShipmentDto>>> GetShipment()
        {
            var lst =  await _shipment.GetShipment();
            return Ok(lst);
        }
    }
}
