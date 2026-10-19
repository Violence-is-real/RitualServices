using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RitualServices.Services
{
    public static class SessionService
    {
        // Хранит текущего авторизованного пользователя
        public static Users CurrentUser { get; set; }

        // Метод для выхода из системы (очистка сессии)
        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
