using AutoMapper;
using FakeBook.Application.DTOs.Post;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;

namespace FakeBook.Application.Services;

public class PostService(
    IPostRepository postRepository,
    IReactionRepository reactionRepository,
    IFriendShipRepository friendshipRepository,
    IMapper mapper)
    : IPostService
{
    private readonly IPostRepository _postRepository = postRepository;
    private readonly IReactionRepository _reactionRepository = reactionRepository;
    private readonly IFriendShipRepository _friendshipRepository = friendshipRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<PostDto> CreatePostAsync(CreatePostDto dto)
    {
        var post = _mapper.Map<Post>(dto);
        post = await _postRepository.AddAsync(post);

        var postDto = _mapper.Map<PostDto>(post.Id);
        return postDto;
    }

    public async Task<bool> UpdatePostAsync(UpdatePostDto dto)
    {
        var post = await _postRepository.GetByIdAsync(dto.Id);
        if (post == null!) return false;

        post.Content = dto.Content;
        post.MediaType = dto.MediaType;
        post.MediaUrl = dto.MediaUrl;

        await _postRepository.UpdateAsync(post, post.Id);
        return true;
    }

    public async Task<bool> DeletePostAsync(int postId, string userId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null!) return false;
        await _postRepository.DeleteAsync(post);
        return true;
    }

    public async Task<PostDto> GetPostByIdAsync(int postId)
    {
        var post = await _postRepository.GetPostWithDetailsAsync(postId);
        if (post == null!) return null!;
        
        var postDto = _mapper.Map<PostDto>(post);
        postDto.LikesCount = await _reactionRepository.GetPostLikesCountAsync(postId);
        postDto.DislikesCount = await _reactionRepository.GetPostDislikesCountAsync(postId);
        
        return postDto;
    }

    public async Task<List<PostDto>> GetUserPostsAsync(string userId)
    {
        var posts  = await _postRepository.GetUserPostsAsync(userId);
        var postDtos = _mapper.Map<List<PostDto>>(posts);

        foreach (var postDto in postDtos)
        {
            postDto.LikesCount = await _reactionRepository.GetPostLikesCountAsync(postDto.Id);
            postDto.DislikesCount = await _reactionRepository.GetPostDislikesCountAsync(postDto.Id);
        }
        return postDtos;
    }

    public async Task<List<PostDto>> GetFriendsPostsAsync(string userId)
    {   
        var posts = await _postRepository.GetFriendsPostsAsync(userId);
        var postDtos = _mapper.Map<List<PostDto>>(posts);

        foreach (var postDto in postDtos)
        {
            postDto.LikesCount = await _reactionRepository.GetPostLikesCountAsync(postDto.Id);
            postDto.DislikesCount = await _reactionRepository.GetPostDislikesCountAsync(postDto.Id);
        }
        return postDtos;
    }

    public async Task<List<PostDto>> GetFriendPostsAsync(string currentUserId, string friendId)
    {
        var areFriends = await _friendshipRepository.AreFriendsAsync(currentUserId, friendId);
        if(!areFriends) return new  List<PostDto>();
        
        var posts = await _postRepository.GetUserPostsAsync(friendId);
        var postDtos = _mapper.Map<List<PostDto>>(posts);
        foreach (var postDto in postDtos)
        {
            postDto.LikesCount = await _reactionRepository.GetPostLikesCountAsync(postDto.Id);
            postDto.DislikesCount = await _reactionRepository.GetPostDislikesCountAsync(postDto.Id);
        }
        
        return postDtos;
    }
}