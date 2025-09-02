using Microsoft.AspNetCore.Mvc;

//using Services;
using Configuration;
using Models;

namespace AppWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CustomerController : Controller
    {
        private readonly ILogger<CustomerController> _logger;
        //private readonly ICustomerService _customerService;
        private readonly Encryptions _encryptions;

        //GET: api/customer/clear
        [HttpGet()]
        [ActionName("CCTest")]
        [ProducesResponseType(200, Type = typeof(string))]
        public IActionResult CCTest(int nrItems = 10)
        {
            try
            {
                _logger.LogInformation($"{nameof(Clear)}");
                return Ok(_customerService.GetCustomers(nrItems));
            }
            catch (Exception ex)
            {
                _logger.LogError($"{nameof(Clear)}: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }
        /*
                                //GET: api/customer/clear
                                [HttpGet()]
                                [ActionName("Clear")]
                                [ProducesResponseType(200, Type = typeof(string))]
                                public IActionResult Clear(int nrItems = 10)
                                {
                                    try
                                    {
                                        _logger.LogInformation($"{nameof(Clear)}");
                                        return Ok(_customerService.GetCustomers(nrItems));
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"{nameof(Clear)}: {ex.Message}");
                                        return BadRequest(ex.Message);
                                    }
                                }

                                //GET: api/customer/encrypted
                                [HttpGet()]
                                [ActionName("Encrypted")]
                                [ProducesResponseType(200, Type = typeof(string))]
                                public IActionResult Encrypted(int nrItems = 10)
                                {
                                    try
                                    {
                                        var customerList = _customerService.GetCustomers(nrItems);
                                        foreach (var item in customerList)
                                        {
                                            item.Token = _encryptions.AesEncryptToBase64(item.CreditCard);
                                            item.CreditCard = null;
                                        }

                                        _logger.LogInformation($"{nameof(Encrypted)}");
                                        return Ok(customerList);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"{nameof(Encrypted)}: {ex.Message}");
                                        return BadRequest(ex.Message);
                                    }
                                }

                                //GET: api/customer/decrypted
                                [HttpGet()]
                                [ActionName("Decrypted")]
                                [ProducesResponseType(200, Type = typeof(string))]
                                public IActionResult Decrypted(string encryptedString)
                                {
                                    try
                                    {
                                        var decryptedString = _encryptions.AesDecryptFromBase64<CreditCard>(encryptedString);

                                        _logger.LogInformation($"{nameof(Decrypted)}");
                                        return Ok(decryptedString);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"{nameof(Decrypted)}: {ex.Message}");
                                        return BadRequest(ex.Message);
                                    }
                                }
                        */
        public CustomerController(Encryptions encryptions, ILogger<CustomerController> logger)
        {
            _logger = logger;
            _encryptions = encryptions;
        }
    }
}

