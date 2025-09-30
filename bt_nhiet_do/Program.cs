//Viết chương trình cho phép người dùng nhập vào nhiệt độ phòng -> nếu nhiệt độ lớn hơn 25 độ -> mở điều hoà ngược lại < 25 độ sẽ yêu cầu không mở

//input: nhietDo (double)
Console.WriteLine($@"Nhập vào nhiệt độ:");
double nhietDo = Convert.ToDouble(Console.ReadLine());
//output: ketQua (string)
string ketQua = "";
//process:
if (nhietDo > 25)
{
    ketQua = "Mở điều hoà!";
}
else
{
    ketQua = "Không mở điều hoà!";
}
//In output ra màn hình
Console.WriteLine(@$"Kết luận: {ketQua} ");
