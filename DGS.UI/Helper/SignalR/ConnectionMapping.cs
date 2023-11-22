using DGS.UI.ViewModels.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR
{
    public static class ConnectionMapping<T>
    {
        private static readonly Dictionary<T, HashSet<string>> _connections = new Dictionary<T, HashSet<string>>();
        private static readonly Dictionary<Guid, ConversationRoomViewModel> _conversationRoomInfo = new Dictionary<Guid, ConversationRoomViewModel>();

        public static int Count
        {
            get
            {
                return _connections.Count;
            }
        }

        public static void Add(T key, string connectionId)
        {
            lock (_connections)
            {
                HashSet<string> connections;
                if (!_connections.TryGetValue(key, out connections))
                {
                    connections = new HashSet<string>();
                    _connections.Add(key, connections);
                }

                lock (connections)
                {
                    connections.Add(connectionId);
                }
            }
        }

        public static IEnumerable<string> GetConnections(T key)
        {
            HashSet<string> connections;
            if (_connections.TryGetValue(key, out connections))
            {
                return connections;
            }

            return Enumerable.Empty<string>();
        }

        public static void Remove(T key, string connectionId)
        {
            lock (_connections)
            {
                HashSet<string> connections;
                if (!_connections.TryGetValue(key, out connections))
                {
                    return;
                }

                lock (connections)
                {
                    connections.Remove(connectionId);

                    if (connections.Count == 0)
                    {
                        _connections.Remove(key);
                    }
                }
            }
        }

        public static void AddConversationRoom(Guid id, Guid reciverId, Guid key, string buyer, string productContent, string title, DateTime date, bool isNew)
        {
            lock (_conversationRoomInfo)
            {
                _conversationRoomInfo[key] = new ConversationRoomViewModel()
                {
                    Id = id,
                    Buyer = buyer,
                    ProductContent = productContent,
                    Date = date,
                    Title = title,
                    UserId = reciverId,
                    IsNew = isNew
                };
            }
        }
    }
}
