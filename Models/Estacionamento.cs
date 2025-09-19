
namespace DesafioAvonade1.Models
{
    public class Estacionamento(decimal initialPrice, decimal pricePerHour)
    {
        public decimal InitialPrice { get; set; } = initialPrice;
        public decimal PricePerHour { get; set; } = pricePerHour;
        public List<string> Vehicles { get; set; } = [];

        public void AddVehicle()
        {
            Console.WriteLine("Digite a placa do veículo que deseja adicionar");
            string licensePlate = Console.ReadLine() ?? string.Empty;

            Vehicles.Add(licensePlate);

            Console.WriteLine($"Veículo com placa {licensePlate} adicionado.");
        }

        public void RemoveVehicle()
        {
            if (Vehicles.Count == 0)
            {
                Console.WriteLine("Não há veículos a serem removidos.");
            }
            else
            {
                Console.WriteLine("Digite a placa do veículo que deseja remover");
                string licensePlate = Console.ReadLine() ?? string.Empty;

                int vehicleIndex = Vehicles.IndexOf(licensePlate);

                if (vehicleIndex >= 0)
                {
                    string removedVehicle = Vehicles[vehicleIndex];
                    Vehicles.RemoveAt(vehicleIndex);

                    int hours;
                    string? input;
                    bool parsed;

                    do
                    {
                        Console.WriteLine("Digite o número de horas que o veículo permaneceu no estacionamento.");
                        input = Console.ReadLine();
                        parsed = int.TryParse(input, out hours);

                        if (!parsed || hours < 0)
                        {
                            Console.WriteLine("Valor inválido. Digite um número inteiro maior ou igual a zero.");
                        }
                    }
                    while (!parsed || hours < 0);

                    decimal finalPrice = InitialPrice + PricePerHour * hours;
                    Console.WriteLine($"O veículo de placa {removedVehicle} permaneceu no estacionamento por {hours} {(hours == 1 ? "hora" : "horas")}. E o valor a ser cobrado é {finalPrice} R$.");

                }
                else
                {
                    Console.WriteLine("Veículo não encontrado");
                }
            }
        }

        public void ListVehicles()
        {
            if (Vehicles.Count == 0)
            {
                Console.WriteLine("Não há veículos no estacionamento.");
            }
            else
            {
                foreach (string vehicle in Vehicles) {
                    Console.WriteLine($"Veículo: {vehicle}");
                }
            }
        }
    }
}