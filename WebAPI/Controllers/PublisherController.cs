using BL.DTOs.Publisher;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PublisherController : ControllerBase
    {
        private readonly IPublisherService _publisherService;

        public PublisherController(IPublisherService publisherService)
        {
            _publisherService = publisherService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPublishers()
        {
            var publishers = await _publisherService.GetAllAsync();
            return Ok(publishers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPublisherById(int id)
        {
            var publisher = await _publisherService.GetByIdAsync(id);
            if (publisher == null)
            {
                return base.NotFound();
            }
            return Ok(publisher);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePublisher(PublisherCreateDTO publisherDto)
        {
            try
            {
                var publisher = await _publisherService.CreateAsync(publisherDto);
                return Ok(publisher);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePublisher(int id, PublisherUpdateDTO publisherDto)
        {
            try
            {
                var publisher = await _publisherService.UpdateAsync(id, publisherDto);
                if (publisher == null)
                {
                    return base.NotFound();
                }
                return Ok(publisher);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublisher(int id)
        {
            var publisher = await _publisherService.DeleteAsync(id);
            if (!publisher)
            {
                return base.NotFound();
            }
            return Ok();
        }
    }
}
