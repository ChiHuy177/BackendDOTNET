
using Lab6.Data;
using Lab6.Models;
using Microsoft.AspNetCore.SignalR;
namespace Lab6.Hubs
{
    public class OnlineUser
    {
        public string Username { get; set; } = string.Empty;
        public string ConnectionId { get; set; } = string.Empty;
    }
    public class ChatHub : Hub
    {
        private readonly ChatDbContext _chatDbContext;

        public ChatHub(ChatDbContext chatDbContext)
        {
            _chatDbContext = chatDbContext;
        }

        private static List<string> _availableRooms = new List<string>
        {
            "General",
            "Technology",
            "Sports",
            "Gaming"
        };

        private static List<OnlineUser> _onlineUsers = new List<OnlineUser>();

        private async Task SaveMessageAsync(string? roomName, string user, string message, MessageType type)
        {
            try
            {
                var msg = new Message
                {
                    SenderId = null,
                    ReceiverId = null,
                    RoomName = roomName,
                    MessageBody = $"{user}: {message}",
                    CreatedAt = DateTime.Now,
                    MessageType = type
                };

                _chatDbContext.Messages.Add(msg);
                await _chatDbContext.SaveChangesAsync();
            } catch
            {

            }
        }

        // broadcast
        public async Task SendMessage(string user, string message)
        {
            await SaveMessageAsync(null, user, message, MessageType.Broadcast);
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        public async Task GetRooms()
        {
            await Clients.Caller.SendAsync("ReceiveRoomsList", _availableRooms);
        }

        public async Task RegisterUser(string username)
        {
            var connectionId = Context.ConnectionId;


            _onlineUsers.RemoveAll(u => u.ConnectionId == connectionId);

            _onlineUsers.Add(new OnlineUser
            {
                Username = username,
                ConnectionId = connectionId
            });

            await BroadcastOnlineUsers();
        }

        private Task BroadcastOnlineUsers()
        {
            var usersDto = _onlineUsers
                .Select(u => new { u.Username, u.ConnectionId })
                .ToList();

            return Clients.All.SendAsync("OnlineUsersUpdated", usersDto);
        }
        public async Task SendPrivateMessage(string receiverConnectionId, string user, string message)
        {
            if (string.IsNullOrWhiteSpace(receiverConnectionId) || string.IsNullOrWhiteSpace(message))
            {
                await Clients.Caller.SendAsync("UserError", "Receiver or message is invalid");
                return;
            }

            await SaveMessageAsync(null, user, message, MessageType.Private);

            await Clients.Client(receiverConnectionId)
                         .SendAsync("ReceivePrivateMessage", user, message);

            await Clients.Caller
                         .SendAsync("ReceivePrivateMessage", user, message);
        }

        // Create a new room
        public async Task CreateRoom(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName))
            {
                await Clients.Caller.SendAsync("RoomError", "Room name cannot be empty");
                return;
            }

            if (_availableRooms.Contains(roomName))
            {
                await Clients.Caller.SendAsync("RoomError", "Room already exists");
                return;
            }

            _availableRooms.Add(roomName);

            // Notify all clients about new room
            await Clients.All.SendAsync("RoomCreated", roomName);
            await Clients.All.SendAsync("ReceiveRoomsList", _availableRooms);
        }

        // Join a room/group
        public async Task JoinRoom(string roomName, string user)
        {
            if (!_availableRooms.Contains(roomName))
            {
                await Clients.Caller.SendAsync("RoomError", "Room does not exist");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);

            // Notify others in the room
            await Clients.OthersInGroup(roomName).SendAsync("UserJoined", user, roomName);

            // Send confirmation to the user who joined
            await Clients.Caller.SendAsync("JoinedRoom", roomName, user);
        }

        // Leave a room/group
        public async Task LeaveRoom(string roomName, string user)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);

            // Notify others in the room
            await Clients.Group(roomName).SendAsync("UserLeft", user, roomName);

            // Confirm to caller
            await Clients.Caller.SendAsync("LeftRoom", roomName);
        }

        // Send message to specific room only
        public async Task SendGroupMessage(string roomName, string user, string message)
        {
            await SaveMessageAsync(roomName, user, message, MessageType.Group);

            await Clients.Group(roomName).SendAsync("ReceiveGroupMessage", roomName, user, message);
        }

        // Handle disconnection
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _onlineUsers.RemoveAll(u => u.ConnectionId == Context.ConnectionId);
            await BroadcastOnlineUsers();

            await base.OnDisconnectedAsync(exception);
        }
    }
}
