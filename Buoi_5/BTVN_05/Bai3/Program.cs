using System;

namespace Bai_3
{
    public class ScoreBoard
    {
        public int Score { get; private set; } = 0;
        public event Action<int>? ScoreChanged;

        public void AddScore(int points)
        {
            if (points <= 0) return;

            Score += points;
            ScoreChanged?.Invoke(Score);
        }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            ScoreBoard board = new ScoreBoard();

            // Lưu biểu thức lambda vào biến Action<int>
            Action<int> showScore = score => Console.WriteLine($"Diem: {score}");

            // 1. Đăng ký lắng nghe sự kiện
            board.ScoreChanged += showScore;

            // 2. Cộng điểm lần lượt
            board.AddScore(10); // Hợp lệ -> cộng lên 10 & phát sự kiện
            board.AddScore(0);  // Bỏ qua
            board.AddScore(20); // Hợp lệ -> cộng lên 30 & phát sự kiện

            // 3. Hủy đăng ký lắng nghe
            board.ScoreChanged -= showScore;

            // 4. Cộng thêm 5 điểm (điểm vẫn tăng nhưng không in thông báo nữa)
            board.AddScore(5);

            Console.WriteLine($"Diem cuoi: {board.Score}");
        }
    }
}