using AutoMapper;
using FakeBook.Application.DTOs.Comment;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;

namespace FakeBook.Application.Services;

public class CommentService(ICommentRespository commentRepository, IMapper mapper) : ICommentService
{
    public async Task<CommentDto> CreateCommentAsync(CreateCommentDto dto)
    {
        var comment = mapper.Map<Comment>(dto);
        comment = await commentRepository.AddAsync(comment);

        var commentWithDetails = await commentRepository.GetCommentWithRepliesAsync(comment.Id);
        return mapper.Map<CommentDto>(commentWithDetails);
    }

    public async Task<bool> UpdateCommentAsync(UpdateCommentDto dto)
    {
        var comment = await commentRepository.GetByIdAsync(dto.Id);
        if (comment.UserId != dto.UserId) return false;

        comment.Content = dto.Content;
        await commentRepository.UpdateAsync(comment, comment.Id);
        return true;
    }

    public async Task<bool> DeleteCommentAsync(int commentId, string userId)
    {
        var comment = await commentRepository.GetByIdAsync(commentId);
        if (comment.UserId != userId) return false;

        await commentRepository.DeleteAsync(comment);
        return true;
    }

    public async Task<List<CommentDto>> GetCommentsByPostIdAsync(int postId)
    {
        var comments = await commentRepository.GetCommentsByPostIdAsync(postId);
        return mapper.Map<List<CommentDto>>(comments);
    }
}