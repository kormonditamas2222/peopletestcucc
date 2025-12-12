using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleProject.Tests
{
    [TestFixture]
    internal class PeopleTest
    {
        People p;
        [SetUp]
        public void SetUp()
        {
            p = new People();
        }
        [Test]
        public void MukodoAtlagSzamitas()
        {
            p.UjSzemely(45);
            p.UjSzemely(90);
            p.UjSzemely(12);
            p.UjSzemely(87);
            Assert.That(p.AtlagEletkor(36, 100), Is.EqualTo(74));
        }
        [Test]
        public void UresListaTeszt()
        {
            Assert.Throws<InvalidOperationException>(() =>
            {
                p.AtlagEletkor(0, 100);
            });
        }
        [Test]
        public void ErvenytelenEletkor()
        {
            p.UjSzemely(67);
            Assert.Throws<ArgumentException>(() => 
            {
                p.AtlagEletkor(-2, 22);
            });
        }
        [Test]
        public void MinNagyobbTeszt()
        {
            p.UjSzemely(13);
            Assert.Throws<ArgumentException>(() => 
            {
                p.AtlagEletkor(23, 22);
            });
        }
        [Test]
        public void HatarErtekTeszt()
        {
            p.UjSzemely(4);
            p.UjSzemely(8);
            Assert.That(p.AtlagEletkor(0, 676476), Is.EqualTo(6));
        }
    }
}
