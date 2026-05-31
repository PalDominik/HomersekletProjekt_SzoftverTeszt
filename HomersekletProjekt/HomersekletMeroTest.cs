using NUnit.Framework;
using System;

namespace HomersekletProjekt.Tests
{
    public class HomersekletMeroTest
    {
        private HomersekletMero mero;

        [SetUp]
        public void Setup()
        {
            mero = new HomersekletMero();
        }

        // Hozzaad()

        [Test]
        public void Hozzaad_ErvenyesAdat_NoveliASzamot()
        {
            mero.Hozzaad(20);

            Assert.AreEqual(1, mero.MeresekSzama());
        }

        [Test]
        public void Hozzaad_ErvenytelenAdat_Exception()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                mero.Hozzaad(100);
            });
        }

        // VanFagy()

        [Test]
        public void VanFagy_Igaz()
        {
            mero.Hozzaad(-10);

            Assert.IsTrue(mero.VanFagy());
        }

        [Test]
        public void VanFagy_Hamis()
        {
            mero.Hozzaad(10);

            Assert.IsFalse(mero.VanFagy());
        }

        // VanKanikula()

        [Test]
        public void VanKanikula_Igaz()
        {
            mero.Hozzaad(40);

            Assert.IsTrue(mero.VanKanikula());
        }

        [Test]
        public void VanKanikula_Hamis()
        {
            mero.Hozzaad(20);

            Assert.IsFalse(mero.VanKanikula());
        }

        // MeresekSzama()

        [Test]
        public void MeresekSzama_UresLista()
        {
            Assert.AreEqual(0, mero.MeresekSzama());
        }

        [Test]
        public void MeresekSzama_TobbElem()
        {
            mero.Hozzaad(1);
            mero.Hozzaad(2);
            mero.Hozzaad(3);

            Assert.AreEqual(3, mero.MeresekSzama());
        }

        // Maximum()

        [Test]
        public void Maximum_EgyertelmuMaximum()
        {
            mero.Hozzaad(10);
            mero.Hozzaad(25);
            mero.Hozzaad(5);

            Assert.AreEqual(25, mero.Maximum());
        }

        [Test]
        public void Maximum_EgyElem()
        {
            mero.Hozzaad(7);

            Assert.AreEqual(7, mero.Maximum());
        }
    }
}