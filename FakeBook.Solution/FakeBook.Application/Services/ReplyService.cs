using AutoMapper;
using FakeBook.Application.DTOs.Reply;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;

namespace FakeBook.Application.Services;

public class ReplyService(IReplyRepository replyRespository, IMapper mapper) : IReplyService
{
    private readonly IReplyRepository _replyRespository = replyRespository;
    private readonly IMapper _mapper = mapper;

    public async Task<ReplyDTO> CreateReplyAsync(CreateReplyDTO dto)
    {
        var reply = _mapper.Map<Reply>(dto);
        reply = await _replyRespository.AddAsync(reply);
        
        return _mapper.Map<ReplyDTO>(reply);
    }

    public async Task<bool> UpdateReplyAsync(UpdateReplyDTO dto)
    {
        var reply = await _replyRespository.GetByIdAsync(dto.Id);
        if(reply == null! || reply.UserId != dto.UserId) return false;
        
        reply.Content = dto.Content;
        await _replyRespository.UpdateAsync(reply, reply.Id);
        return true;
    }

    public async Task<bool> DeleteReplyAsync(int replyId, string userId)
    {
      var reply = await _replyRespository.GetByIdAsync(replyId);
      if(reply == null! || reply.UserId != userId) return false;
      await _replyRespository.DeleteAsync(reply);
      return true;
    }

    public async Task<List<ReplyDTO>> GetRepliesByCommentIdAsync(int commentId)
    {
        var replies = await _replyRespository.GetRepliesByCommentIdAsync(commentId);
        return _mapper.Map<List<ReplyDTO>>(replies);
    }
}