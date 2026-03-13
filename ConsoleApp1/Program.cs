double resultado20 = SalarioEmpleado(5, 50);
Console.WriteLine("20 Resultado: " + resultado20);
static double SalarioEmpleado(int dias, double pago)
{
	return dias * pago;
}