namespace controleBancario.Model
{
    public class Conta
    {
        public double Saldo { get; protected set; }
        public Cliente Titular { get; set; }

        public virtual void Depositar(double valor)
        {
            if (valor > 0) Saldo += valor;
        }

        public virtual void Sacar(double valor)
        {
            if (valor > 0 && Saldo >= valor) Saldo -= valor;
        }
    }
}