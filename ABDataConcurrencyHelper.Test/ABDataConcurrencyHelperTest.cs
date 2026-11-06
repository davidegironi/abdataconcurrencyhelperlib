using System;
using System.Linq;
using System.Configuration;
using System.Data.SqlClient;
using NUnit.Framework;
using System.Collections.Generic;
using AB.DataConcurrencyHelper.Objects;

namespace AB.DataConcurrencyHelper.Test
{
    [TestFixture]
    public class ABDataConcurrencyHelperTest
    {
        private string logUsername = "TestUser";
        private string application = "TestApp";
        private ABDataConcurrencyHelper dataConcurrencyHelper = null;

        public ABDataConcurrencyHelperTest()
        {
            dataConcurrencyHelper = new ABDataConcurrencyHelper(ConfigurationManager.AppSettings["concurrencyHelperConnectionString"]);

            CleanTestData();
        }

        private void CleanTestData()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["concurrencyHelperConnectionString"];
            sqlConnection.Open();

            new SqlCommand(@"DELETE FROM dch_connectionsstatus WHERE connectionsstatus_logusername = '" + logUsername + "'", sqlConnection).ExecuteNonQuery();
        }

        [Test]
        public void SetStats1()
        {
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "1", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "1", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(false));
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "2", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));
        }

        [Test]
        public void GetStatus1()
        {
            Assert.That(dataConcurrencyHelper.GetStatus("DB1", "Table1", "3"), Is.EqualTo(null));
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "3", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));
            Assert.That(dataConcurrencyHelper.GetStatus("DB1", "Table1", "3"), Is.EqualTo(ABDataConcurrencyHelper.Status.Editing));
        }

        [Test]
        public void ResetStatus1()
        {
            Assert.That(dataConcurrencyHelper.ResetStatus("DB1", "Table1", "4"), Is.EqualTo(false));
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "4", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));
            Assert.That(dataConcurrencyHelper.ResetStatus("DB1", "Table1", "4"), Is.EqualTo(true));
        }
        
        [Test]
        public void List1()
        {
            List<ConnectionsStatus> connectionsStatus = dataConcurrencyHelper.List().ToList();
            foreach (ConnectionsStatus c in connectionsStatus.Where(r => r.Logusername == logUsername))
                Assert.That(dataConcurrencyHelper.Remove(c.Id), Is.EqualTo(true));
            
            connectionsStatus = dataConcurrencyHelper.List().ToList();
            Assert.That(connectionsStatus.Where(r => r.Logusername == logUsername).Count(), Is.EqualTo(0));

            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "7", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "8", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));

            connectionsStatus = dataConcurrencyHelper.List().ToList();
            Assert.That(connectionsStatus.Where(r => r.Logusername == logUsername).Count(), Is.EqualTo(2));
        }

        [Test]
        public void Remove1()
        {
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "5", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "6", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));

            List<ConnectionsStatus> connectionsStatus = dataConcurrencyHelper.List().ToList();
            Assert.That(connectionsStatus.Where(r => r.Logusername == logUsername).Count(), Is.AtLeast(1));

            int lastIdremoved = -1;
            foreach (ConnectionsStatus c in connectionsStatus.Where(r => r.Logusername == logUsername))
            {
                lastIdremoved = c.Id;
                Assert.That(dataConcurrencyHelper.Remove(c.Id), Is.EqualTo(true));
            }

            connectionsStatus = dataConcurrencyHelper.List().ToList();
            Assert.That(connectionsStatus.Where(r => r.Logusername == logUsername).Count(), Is.EqualTo(0));

            Assert.That(dataConcurrencyHelper.Remove(lastIdremoved), Is.EqualTo(false));
        }

        [Test]
        public void Purge1()
        {
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "9", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));

            Assert.That(dataConcurrencyHelper.PurgeConnectionsStatus(-1), Is.AtLeast(1));

            Assert.That(dataConcurrencyHelper.PurgeConnectionsStatus(100), Is.EqualTo(0));
        }

        [Test]
        public void Find1()
        {
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "10", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));

            List<ConnectionsStatus> connectionsStatus = dataConcurrencyHelper.List().ToList();
            Assert.That(connectionsStatus.Where(r => r.Logusername == logUsername).Count(), Is.AtLeast(1));

            foreach (ConnectionsStatus c in connectionsStatus.Where(r => r.Logusername == logUsername))
            {
                Assert.That(dataConcurrencyHelper.Find(c.Id), Is.Not.EqualTo(null));
            }
        }

        [Test]
        public void Find2()
        {
            Assert.That(dataConcurrencyHelper.SetStatus("DB1", "Table1", "11", application, logUsername, ABDataConcurrencyHelper.Status.Editing), Is.EqualTo(true));

            Assert.That(dataConcurrencyHelper.Find("DB1", "Table1", "11"), Is.Not.EqualTo(null));
            Assert.That(dataConcurrencyHelper.Find("DB1", "Table1xx", "1"), Is.EqualTo(null));
        }

        [Test]
        public void KeyPairsDictionaryToJson1()
        { 
            Dictionary<string, object> dictionary = null;
            string actual = null;
            string expected = null;

            dictionary = new Dictionary<string, object>() {
                { "uno", "1" }
            };
            actual = ABDataConcurrencyHelper.KeyPairsDictionaryToJson(dictionary);
            expected = "{ \"uno\": 1 }";
            Assert.That(actual, Is.EqualTo(expected));

            dictionary = new Dictionary<string, object>() {
                { "uno", "1" },
                { "due", "aaa" }
            };
            actual = ABDataConcurrencyHelper.KeyPairsDictionaryToJson(dictionary);
            expected = "{ \"uno\": 1, \"due\": \"aaa\" }";
            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}
