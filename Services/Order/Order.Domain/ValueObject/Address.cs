using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Domain.ValueObject
{
    public record Address
    {
        public string LastName { get; } = default!;
        public string FirstName { get; } = default!;
        public string EmailAddress { get; } = default!;
        public string AddressLine { get; } = default!;
        public string Country { get; } = default!;
        public string State { get; } = default!;
        public string PostalCode { get; } = default!;

        protected Address() { }

        private Address(string lastName, string firstName, string emailAddress, string addressLine, string country, string state, string postelCode)
        {
            LastName = lastName;
            FirstName = firstName;
            EmailAddress = emailAddress;
            AddressLine = addressLine;
            Country = country;
            State = state;
            PostalCode = postelCode;
        }

        public static Address Of(string lastName, string firstName, string emailAddress, string addressLine, string country, string state, string postelCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(emailAddress);
            ArgumentException.ThrowIfNullOrWhiteSpace(addressLine);

            return new Address(
                lastName,
                firstName,
                emailAddress,
                addressLine,
                country,
                state,
                postelCode
            );
        }
    }
}
