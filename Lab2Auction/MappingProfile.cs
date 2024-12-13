// MappingProfile.cs
using AutoMapper;
using Lab2Auction.Models;
using Lab2Auction.ViewModels;
namespace Lab2Auction
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Map between AuctionDb and Auction VM
            CreateMap<AuctionDb, AuctionCreateVM>().ReverseMap();
            CreateMap<AuctionDb, AuctionEditVM>().ReverseMap();
            CreateMap<AuctionDb, AuctionDetailVM>();
            CreateMap<AuctionDb, AuctionDeleteVM>();
            // Map between BidDb and Bid VM
            CreateMap<BidDb, BidCreateVM>().ReverseMap();
            CreateMap<BidDb, BidDetailVM>()
                .ForMember(dest => dest.AuctionName, opt => opt.MapFrom(src => src.Auction.Name))
                .ForMember(dest => dest.BidderEmail, opt => opt.MapFrom(src => src.UserEmail))  
                .ForMember(dest => dest.AuctionOwnerEmail, opt => opt.MapFrom(src => src.Auction.UserEmail));  
            CreateMap<BidDb, BidDeleteVM>()
                .ForMember(dest => dest.AuctionName, opt => opt.MapFrom(src => src.Auction.Name));
                
        }
    }
}