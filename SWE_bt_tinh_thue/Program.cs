/*
Viết chương trình cho kế toán nhập vào số lương, yêu cầu tính thuế thu nhập cá nhân trên các hạng mức tương ứng:
    Nếu thu nhập ≤ 5 triệu đồng → ✅ Miễn thuế
    Nếu thu nhập > 5 triệu và ≤ 10 triệu đồng → 💰 Thuế 10%
    Nếu thu nhập > 10 triệu đồng → 💸 Thuế 20%
*/
//input: Lương nhập vào (double)
Console.Write($@"Nhập vào lương của bạn:");
double luong = double.Parse(Console.ReadLine());
//output: thue (double)
double thue = 0;
//process:
thue = luong switch
{
    <= 5_000_000 => 0,
    > 5_000_000 and <= 10_000_000 => luong * 10 / 100,
    > 10_000_000 => luong * 20 / 100,
};
//In kết quả ra màn hình
Console.Write($@"Thuế thu nhập dựa trên lương {luong.ToString("N0")} là {thue.ToString("N0")} ");

