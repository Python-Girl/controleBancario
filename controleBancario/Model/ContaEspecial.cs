namespace controleBancario.Model
{
    public class ContaEspecial : Conta
    {
        public double Limite { get; set; }

        public override void Sacar(double valor)
        {
            if (valor > 0 && (Saldo + Limite) >= valor)
            {
                Saldo -= valor;
            }
        }
    }
}