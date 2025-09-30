//dotnet: asp.net web form -> .net mvc (3 4 5 6)  -> .net core (2.0,3.0,3.1, 5, 6 , 7 ,8 ,9)
//input: soTrangPhuc: int
Console.WriteLine($@"Chọn số từ 1->4: ");
int soTrangPhuc = Convert.ToInt32(Console.ReadLine());
//output: ketQua (string)
string ketQua = "";
//process
ketQua = soTrangPhuc switch
{
    1 => "Nắng",
    2 => "Mưa",
    3 => "Lạnh",
    4 => "Tuyết",
    _ => "Không xác định"
};
//In kết quả ra màn hình
Console.WriteLine($@"Trang phục đề xuất: {ketQua}");

