using System;
using System.Collections.Generic;

namespace PaymentGateway
{
    class User
    {
        public string Username { get; }
        public string Password { get; }
        public string Name { get; }

        public User(string username, string password, string name)
        {
            Username = username;
            Password = password;
            Name = name;
        }

        public void Connect()
        {
            Console.WriteLine($"{Name} is now connected to the payment gateway.");
        }

        public void Disconnect()
        {
            Console.WriteLine($"{Name} is now disconnected from the payment gateway.");
        }
    }

    abstract class Account
    {
        public User Owner { get; }
        public string Type { get; }
        public string Number { get; }

        public Account(User owner, string type, string number)
        {
            Owner = owner;
            Type = type;
            Number = number;
        }
    }

    class BankAccount : Account
    {
        private Dictionary<string, decimal> _balances = new Dictionary<string, decimal>();

        public BankAccount(User owner, string type, string number) : base(owner, type, number)
        {
            _balances.Add("USD", 0.0m);
            _balances.Add("EUR", 0.0m);
            _balances.Add("GBP", 0.0m);
        }

        public void Deposit(string currency, decimal amount)
        {
            _balances[currency] += amount;
            Console.WriteLine($"Deposited {amount} {currency} to account {Number}.");
        }

        public void Withdraw(string currency, decimal amount)
        {
            if (_balances[currency] >= amount)
            {
                _balances[currency] -= amount;
                Console.WriteLine($"Withdrew {amount} {currency} from account {Number}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient balance in {currency} account.");
            }
        }

        public void Transfer(string currency, decimal amount, string targetAccountNumber)
        {
            if (_balances[currency] >= amount)
            {
                _balances[currency] -= amount;
                Console.WriteLine($"Transferred {amount} {currency} from account {Number} to account {targetAccountNumber}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient balance in {currency} account.");
            }
        }
    }

    class SharesBondsAccount : Account
    {
        private Dictionary<string, decimal> _shares = new Dictionary<string, decimal>();
        private Dictionary<string, decimal> _bonds = new Dictionary<string, decimal>();

        public SharesBondsAccount(User owner, string type, string number) : base(owner, type, number)
        {
            _shares.Add("IBM", 0.0m);
            _bonds.Add("GOV", 0.0m);
        }

        public void BuyShares(string symbol, decimal amount, decimal price)
        {
            // buy shares
            if (!_shares.ContainsKey(symbol))
            {
                _shares[symbol] = 0;
            }
            _shares[symbol] += amount;

            Console.WriteLine($"Bought {amount} shares of {symbol} at {price} for account {Number}.");
        }

        public void SellShares(string symbol, decimal amount, decimal price)
        {
            // sell shares
            if (_shares[symbol] >= amount)
            {
                _shares[symbol] -= amount;
                Console.WriteLine($"Sold {amount} shares of {symbol} at {price} for account {Number}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient shares of {symbol} in account.");
            }
        }

        public void TransferShares(string symbol, decimal amount, string targetAccountNumber)
        {
            // transfer shares to another account
            if (_shares[symbol] >= amount)
            {
                _shares[symbol] -= amount;
                Console.WriteLine($"Transferred {amount} shares of {symbol} from account {Number} to account {targetAccountNumber}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient shares of {symbol} in account.");
            }
        }
        public void BuyBonds(string symbol, decimal amount, decimal price)
        {
            if (!_bonds.ContainsKey(symbol))
            {
                _bonds[symbol] = 0;
            }
            _bonds[symbol] += amount;
            Console.WriteLine($"Bought {amount} bonds of {symbol} at {price} for account {Number}.");
        }

        public void SellBonds(string symbol, decimal amount, decimal price)
        {
            // sell bonds
            if (_bonds[symbol] >= amount)
            {
                _bonds[symbol] -= amount;
                Console.WriteLine($"Sold {amount} bonds of {symbol} at {price} for account {Number}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient bonds of {symbol} in account.");
            }
        }

        public void TransferBonds(string symbol, decimal amount, string targetAccountNumber)
        {
            // transfer bonds to another account
            if (_bonds[symbol] >= amount)
            {
                _bonds[symbol] -= amount;
                Console.WriteLine($"Transferred {amount} bonds of {symbol} from account {Number} to account {targetAccountNumber}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient bonds of {symbol} in account.");
            }
        }
    }

    class GoodsAccount : Account
    {
        public string GoodsType { get; }
        public string TradingUnit { get; }
        public decimal Amount { get; private set; }

        public GoodsAccount(User owner, string type, string number, string goodsType, string tradingUnit) : base(owner, type, number)
        {
            GoodsType = goodsType;
            TradingUnit = tradingUnit;
            Amount = 0.0m;
        }

        public void Buy(decimal amount, decimal price)
        {
            Amount += amount;
            Console.WriteLine($"Bought {amount} {TradingUnit} of {GoodsType} at {price} for account {Number}.");
        }

        public void Sell(decimal amount, decimal price)
        {
            if (Amount >= amount)
            {
                Amount -= amount;
                Console.WriteLine($"Sold {amount} {TradingUnit} of {GoodsType} at {price} for account {Number}.");
            }
            else
            {
                Console.WriteLine($"Error: insufficient {TradingUnit} of {GoodsType} in account.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // create some test users
            User alice = new User("alice123", "password1", "Alice");
            User bob = new User("bob456", "password2", "Bob");

            // create some test accounts
            BankAccount aliceUSD = new BankAccount(alice, "personal", "12345678-USD");
            BankAccount aliceEUR = new BankAccount(alice, "personal", "12345678-EUR");
            SharesBondsAccount aliceStocks = new SharesBondsAccount(alice, "investment", "87654321");
            GoodsAccount aliceGold = new GoodsAccount(alice, "commodity", "13579246", "Gold", "grams");

            BankAccount bobGBP = new BankAccount(bob, "personal", "24681357-GBP");
            SharesBondsAccount bobBonds = new SharesBondsAccount(bob, "investment", "13579024");
            GoodsAccount bobSilver = new GoodsAccount(bob, "commodity", "97531024", "Silver", "ounces");
            // test some account actions
            aliceUSD.Deposit("USD", 1000.0m);
            aliceUSD.Withdraw("USD", 500.0m);
            aliceUSD.Transfer("USD", 200.0m, bobGBP.Number);

            aliceStocks.BuyShares("AAPL", 100, 135.50m);
            aliceStocks.SellShares("AAPL", 50, 137.75m);
            aliceStocks.TransferShares("AAPL", 25, bobBonds.Number);

            bobBonds.BuyBonds("GOVT", 500, 103.25m);
            bobBonds.SellBonds("GOVT", 300, 102.50m);
            bobBonds.TransferBonds("GOVT", 150, aliceStocks.Number);

            aliceGold.Buy(5.5m, 1760.0m);
            aliceGold.Sell(3.25m, 1800.0m);
            aliceGold.Sell(3.25m, 1780.0m);
            bobSilver.Buy(100.0m, 25.0m);
            bobSilver.Sell(50.0m, 27.0m);

            Console.ReadLine();
        }
    }
}

