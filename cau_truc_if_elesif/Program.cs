//Viết chương trình cho phép người dùng nhập vào 1 số từ 1 -> 4 để chọn trang phục tương ứng. Nếu người dùng nhập 1 số khác không có trong đề xuất thì chương trình báo lỗi không xác định.

//input: nhập vào 1 số (int)
Console.WriteLine($@"Chọn 1 số từ 1 -> 4:");
int so = Convert.ToInt32(Console.ReadLine());
//output: ketQua (string)
string ketQua = "";
//process:
if (so == 1)
{
    ketQua = "Nắng";
}
else if (so == 2)
{
    ketQua = "Mưa";
}
else if (so == 3)
{
    ketQua = "Lạnh";
}
else if (so == 4)
{
    ketQua = "Tuyết";
}
else //Else cuối cùng mang ý nghĩa là không rơi vào bất kì trường hợp if hoặc else if nào ở trên
{
    ketQua = "Không xác đinh";
}
//In kết quả ra màn hình
Console.WriteLine($@"Trang phục đề xuất: {ketQua}");
