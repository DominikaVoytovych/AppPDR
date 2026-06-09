namespace WinAppPDR
{
    public class CustomTestProject
    {
        public string TestName { get; set; } = "Новий тест";
        // Використовуємо QuestionData, який вже має властивості
        public List<QuestionData> Questions { get; set; } = new List<QuestionData>();
    }
}