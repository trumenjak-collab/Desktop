namespace lab9
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public class Notes
    {
        public Notes() { db = new EntityDB(); }

        public IEnumerable GetAllNotes()
        {
            return db.Notes;
        }
        private EntityDB db;
    }
}
