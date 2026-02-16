using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace tgbot_test
{
	/// <summary>
	/// ! Автоформатирование !
	/// </summary>
	public class Host
	{
		public Action<ITelegramBotClient, Update>? OnMessage;

		/// <summary>
		/// Опа у меня не подтянулись изменения.
		/// Я так понимаю ты сделал два проекта и они оба связаны
		/// Не знаю правильно ли это но будто можно было сделать 1 общее решение (Solution)
		/// И два модуля
		/// 1)Прога
		/// 2)БД
		/// </summary>
		private readonly UserRepository _user;
		private readonly Interact _interact;
		private TelegramBotClient _bot;

		public Host(string token, UserRepository user, Interact interact)
		{
			_user = user;
			_bot = new TelegramBotClient(token);
			_interact = interact;
		}
		public void Start()
		{
			_bot.StartReceiving(UpdateHandler, ErrorHandler);
			/// Можно вынести в константы по проекту
			/// Условно у тебя сейчас только 1 сообщение "Бот запущен" а после их может быть много
			/// А потом тебе вдруг понадобится обновить язык сообщений и Оп-ля придется все вручную менять
			Console.WriteLine("Бот запущен");
		}

		private async Task ErrorHandler(ITelegramBotClient client, Exception exception, HandleErrorSource source, CancellationToken token)
		{
			Console.WriteLine("Ошибка: " + exception.Message);
			await Task.CompletedTask;
		}

		private async Task UpdateHandler(ITelegramBotClient client, Update update, CancellationToken token)
		{
			Console.WriteLine($"Пришло сообщение: {update.Message?.Text ?? "не текст"}");
			/// Оформление ИФа
			if (_interact != null)
			{
				await _interact.OnMessage(client, update);
			}
			await Task.CompletedTask;
		}
	}
}
