// int a = 5;
// int b = 3;
// int c = 5;

// // snippet: cwl => Console.WriteLine($@"")
// //So sánh = : a có bằng b hay không 
// Console.WriteLine($@"a = b: {a == b}");
// Console.WriteLine($@"a == c: {a == c}");
// Console.WriteLine($@"a >= b: Lớn hơn hoặc bằng b: {a >= b}");
// Console.WriteLine($@"a >= c: Lớn hơn hoặc bằng c: {a >= c}");
// Console.WriteLine($@"a > c: a lớn hơn c: {a > c}"); //False
// Console.WriteLine($@"a < c: a bé hơn c: {a < c}"); //False
// Console.WriteLine($@"a != c: a khác c: {a != c}"); //False
//------------------------------------------------------------------------------------------
// Cho người dùng nhập vào 1 số: Nếu nhập số dương thì hiển thị ok
// Console.WriteLine($@"Nhập vào 1 số:");
// int number = Convert.ToInt32(Console.ReadLine());
// if (number > 0) // if(True) hoặc if (False)
// {
//     //Hành động thực thi khi if(True)
//     Console.WriteLine($@"Ok");
// }
// Console.WriteLine($@"Kết thúc chương trình");

//------------------------------
//Cấu trúc rẻ nhánh: if else 
Console.WriteLine($@"Nhập vào số nguyên N:");
int soNguyen = Convert.ToInt32(Console.ReadLine());
if (soNguyen % 2 == 0) // số chia lấy dư cho 2 => nếu == 0 là số chẵn
{
    Console.Write($@"Số chẵn");
}
else
{
    Console.Write($@"Số lẻ");
}



