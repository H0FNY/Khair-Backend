using CloudinaryDotNet;
using Khier.Models;
using Khier.Repository;
using Microsoft.AspNetCore.Identity;

namespace Khier
{
    public class UnitOfWork
    {
        public Cloudinary Cloudinary { get; }

        private readonly KhierContext db;
        public UnitOfWork(KhierContext db, Cloudinary cloudinary)
        {
            this.db = db;
            Cloudinary = cloudinary;
        }
        AidRepo _aidRepo;
        public AidRepo AidRepo
        {
            get
            {
                if (_aidRepo == null) _aidRepo = new AidRepo(db);
                return _aidRepo;
            }
        }
        CaseEntityRepo _caseEntityRepo;
        public CaseEntityRepo CaseEntityRepo
        {
            get
            {
                if (_caseEntityRepo == null) _caseEntityRepo = new CaseEntityRepo(db);
                return _caseEntityRepo;
            }
        }

        FamilyRepo _familyRepo;
        public FamilyRepo FamilyRepo
        {
            get
            {
                if (_familyRepo == null) _familyRepo = new FamilyRepo(db);
                return _familyRepo;
            }
        }

        HouseRepo _houseRepo;
        public HouseRepo HouseRepo
        {
            get
            {
                if (_houseRepo == null) _houseRepo = new HouseRepo(db);
                return _houseRepo;
            }
        }

        ImagesRepo _imagesRepo;
        public ImagesRepo ImagesRepo
        {
            get
            {
                if (_imagesRepo == null) _imagesRepo = new ImagesRepo(db);
                return _imagesRepo;
            }
        }

        IncomeRepo _incomeRepo;
        public IncomeRepo IncomeRepo
        {
            get
            {
                if (_incomeRepo == null) _incomeRepo = new IncomeRepo(db);
                return _incomeRepo;
            }
        }

        PhoneRepo _phoneRepo;
        public PhoneRepo PhoneRepo
        {
            get
            {
                if (_phoneRepo == null) _phoneRepo = new PhoneRepo(db);
                return _phoneRepo;
            }
        }

        SpendRepo _spendRepo;
        public SpendRepo SpendRepo
        {
            get
            {
                if (_spendRepo == null) _spendRepo = new SpendRepo(db);
                return _spendRepo;
            }
        }

        UserRepo _userRepo;
        public UserRepo UserRepo
        {
            get
            {
                if (_userRepo == null) _userRepo = new UserRepo(db);
                return _userRepo;
            }
        }
        public void Save()
        {
            db.SaveChanges();
        }
    }
}
