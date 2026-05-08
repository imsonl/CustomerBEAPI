$connString = "Server=DESKTOP-CO7MKM3;Database=CustomerDB;Trusted_Connection=True;TrustServerCertificate=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connString)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "ALTER TABLE RestaurantTable ALTER COLUMN Location varchar(255) not null; ALTER TABLE RestauntCustomers ALTER COLUMN FullName varchar(255) not null; ALTER TABLE RestauntCustomers ALTER COLUMN PhoneNumber varchar(50) not null; ALTER TABLE RestauntCustomers ALTER COLUMN Email varchar(255); ALTER TABLE TimeSlots ALTER COLUMN StoreName varchar(255) not null; ALTER TABLE TableReservations ALTER COLUMN SpecificRequest varchar(1000);"
$cmd.ExecuteNonQuery()
$conn.Close()
echo "Database fixed!"
