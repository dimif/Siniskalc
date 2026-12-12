namespace Siniskalc.DeathRally.Entities
{
    using System.Collections.Generic;
    using Siniskalc.Core.Entities;

    /// <summary>
    /// A car a driver can own: its number in the record of a driver, its name in the shop, and how far the shop upgrades its engine, tires
    /// and armor. A higher upgrade than the car takes loads, but the car is then very slow.
    /// </summary>
    public sealed class Car : AbstractEnumeration
    {
        public static readonly Car Vagabond = new("Vagabond", 0, 1, 2, 1);
        public static readonly Car Dervish = new("Dervish", 1, 2, 2, 2);
        public static readonly Car Sentinel = new("Sentinel", 2, 2, 3, 2);
        public static readonly Car Shrieker = new("Shrieker", 3, 3, 3, 3);
        public static readonly Car Wraith = new("Wraith", 4, 3, 4, 3);
        public static readonly Car Deliverator = new("Deliverator", 5, 4, 4, 4);

        private Car(string name, byte code, int maxEngine, int maxTires, int maxArmor)
            : base(name, code)
        {
            this.MaxEngine = maxEngine;
            this.MaxTires = maxTires;
            this.MaxArmor = maxArmor;
        }

        /// <summary>
        /// Gets every car, from the cheapest to the dearest.
        /// </summary>
        public static IReadOnlyList<Car> All => GetAll<Car>();

        /// <summary>
        /// Gets the highest engine upgrade the shop sells for this car.
        /// </summary>
        public int MaxEngine { get; }

        /// <summary>
        /// Gets the highest tire upgrade the shop sells for this car.
        /// </summary>
        public int MaxTires { get; }

        /// <summary>
        /// Gets the highest armor upgrade the shop sells for this car.
        /// </summary>
        public int MaxArmor { get; }

        /// <summary>
        /// Finds the car with a number of the record of a driver.
        /// </summary>
        /// <param name="code">The number in the record.</param>
        /// <returns>The car, or <see langword="null"/> when the number is no car the shop sells.</returns>
        public static Car? Find(int code) => code is >= 0 and <= byte.MaxValue ? FromCode<Car>((byte)code) : null;
    }
}
