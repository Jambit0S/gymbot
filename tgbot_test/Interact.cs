using GymBot.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace tgbot_test
{
    public class Interact
    {
        private readonly UserRepository _user;

        public Interact(UserRepository user)
        {
            _user = user;
        }

        public async Task OnMessage(ITelegramBotClient client, Update update)
        {
            if (update.Message == null) return; // опять форматированиние
            string usermessage = update.Message.Text ?? ""; // String.Empty
            switch (usermessage)
            {
                /// switch - мощный инструмент но нужно аккуратно
                /// Что будет если ты переименнешь команду\кнопку? Может быть стоит обращаться к опперации (Например вынести их куда то)
                case "/start": // вынести в контсатанты 
                    bool added = await _user.AddUserIfNotExist(update.Message.Chat.Id, update.Message.From?.Username ?? ""); // String.Empty
                    if (added)
                    {
                        await client.SendMessage(update.Message.Chat.Id, "Теперь ты в файлах Эйпштена, пидар."); // вынести в константы
                    }
                    break;
                case "/me":
                    await client.SendMessage(update.Message.Chat.Id, $"Твой id: {update.Message.Chat.Id}\nТвой ник: {update.Message.From?.Username ?? "Нет ника"}");
                    break;
                default:
					/// 445584914 - Мэджик филд 
                    
                    /// Проверки на null везде это конечно хорошо но в некоторых местах оно избыточно
                    /// Обычно смотрим просто на сферу деятельности
                    /// Тут как понимаю идет проверка что сообщение существует? Но как мы тогда зашли в обработку на получение сообщения
                    /// Зачем проверять ID чата? его шоль может и не быть?
					await client.SendMessage(update.Message?.Chat.Id ?? 445584914, update.Message?.Text ?? "[не текст]"); // 445584914 что за хуйня 
                    break;
            }
        }
    }
}
