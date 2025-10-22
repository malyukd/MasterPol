using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using AppMasterPol;

namespace UnitTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Partner_Exists()
        {
            var partner = new Partner();

            Assert.IsNotNull(partner);

        }
        [TestMethod]
        public void Partner_SetRating()
        {
            int excpecting = 5;
            var partner = new Partner();
            partner.setRating(5);
            Assert.IsTrue(excpecting==partner.getRating());
        }
        [TestMethod]
        public void Partner_SetId()
        {
            int excpecting = 5;
            var partner = new Partner();
            partner.setId(5);
            Assert.IsTrue(excpecting == partner.getId());
        }
        [TestMethod]
        public void Partner_WrongId()
        {
            var partner = new Partner();
            Assert.IsFalse(partner.setId(-3));
        }
        [TestMethod]
        public void Partner_WrongRating1()
        {
            var partner = new Partner();
            Assert.IsFalse(partner.setRating(-3));
        }
        [TestMethod]
        public void Partner_WrongRating2()
        {
            var partner = new Partner();
            Assert.IsFalse(partner.setRating(12));
        }
    }
}
