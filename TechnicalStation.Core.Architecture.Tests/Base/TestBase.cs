using System.Reflection;
using NetArchTest.Rules;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Customer.Register;
using TechnicalStation.Core.Infrastructure.Dal;

namespace TechnicalStation.Core.Architecture.Tests.Base
{
    public abstract class TestBase
    {
        protected static Assembly ApplicationAssembly => typeof(RegisterCustomerCommand).Assembly;

        protected static Assembly DomainAssembly => typeof(Core.Domain.Customer.Customer).Assembly;

        protected static Assembly InfrastructureAssembly => typeof(RepositoryFactory).Assembly;

        protected static void AssertAreImmutable(IEnumerable<Type> types)
        {
            List<Type> failingTypes = new List<Type>();
            foreach (var type in types)
            {
                //type.GetFields().Any(x => !x.IsInitOnly) ||

                var collection = type.GetProperties().Where(x => x.GetSetMethod() != null).ToList();
                if (collection.Count > 0)
                {
                    failingTypes.Add(type);
                    Console.WriteLine($"{type.FullName} violates the AssertAreImmutable rule");
                    //break;
                }
            }

            AssertFailingTypes(failingTypes);
        }

        protected static void AssertFailingTypes(IEnumerable<Type> types)
        {
            Assert.That(types, Is.Null.Or.Empty);
        }

        protected static void AssertArchTestResult(TestResult result)
        {
            AssertFailingTypes(result.FailingTypes);
        }
    }
}
