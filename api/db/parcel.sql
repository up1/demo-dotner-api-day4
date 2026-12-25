-- Table and column names follow requirements/api_2_search_parcel.md, where every column is a string.
-- province and district hold the ids found in the token (province_id, district_id).
-- geom is WKT in WGS 84 (longitude latitude).
CREATE TABLE parcel (
    parcelno             text NOT NULL,
    cadastremapno        text NOT NULL,
    road                 text,
    unit                 text,
    village              text,
    district             text,
    province             text,
    purpose              text,
    additionalstatements text,
    status               text,
    area                 text,
    geom                 text,
    perimeter            text,
    qualitystatus        text,
    description          text,
    geoid                text,
    villagecode          text,
    isstate              text,
    owner_check          text,
    cadastremapno_old    text,
    gid                  text PRIMARY KEY,
    valid_from           text,
    valid_till           text,
    history              text,
    urbanizationlevel    text,
    landvaluezone_number text,
    roadtype             text,
    updated              text,
    app_type             text,
    parcelno_old         text,
    placeholder_geometry text,
    survey_source        text,
    road_reserve         text,
    address_id           text,
    stateland_aquisition text
);

-- 10 sample parcels:
--   admin sees all 10, province 10 sees 7, district 1001 sees 4
INSERT INTO parcel
    (gid, parcelno, cadastremapno, road, village, district, province, purpose, status, area, owner_check, updated, geom)
VALUES
    ('1', 'P-104-2210', 'CM-08A', '14 Wharfside Ave', 'Village 1', '1001', '10', 'C-2', 'active', '2180', 'Bayside Cold Storage LLC', '2026-11-18',
     'POLYGON((100.500000 13.750000, 100.500432 13.750000, 100.500432 13.750422, 100.500000 13.750422, 100.500000 13.750000))'),
    ('2', 'P-108-4401', 'CM-08A', '82 Piermont Rd', 'Village 2', '1001', '10', 'IND-1', 'active', '4650', 'Northport Marine Supply', '2026-10-04',
     'POLYGON((100.510000 13.755000, 100.510631 13.755000, 100.510631 13.755617, 100.510000 13.755617, 100.510000 13.755000))'),
    ('3', 'P-204-8812', 'CM-14B', '19 Canal Lock Rd', 'Village 3', '1001', '10', 'R-1', 'active', '1420', 'Clara Lindqvist', '2026-12-15',
     'POLYGON((100.520000 13.760000, 100.520349 13.760000, 100.520349 13.760341, 100.520000 13.760341, 100.520000 13.760000))'),
    ('4', 'P-204-8815', 'CM-14B', '23 Canal Lock Rd', 'Village 1', '1001', '10', 'R-1', 'active', '1385', 'Tomasz Zielinski', '2026-10-30',
     'POLYGON((100.530000 13.765000, 100.530344 13.765000, 100.530344 13.765336, 100.530000 13.765336, 100.530000 13.765000))'),
    ('5', 'P-209-5501', 'CM-14B', '88 Alder Creek Ct', 'Village 2', '1002', '10', 'R-2', 'active', '780', 'Nadia Al-Mansoor', '2026-11-05',
     'POLYGON((100.540000 13.770000, 100.540258 13.770000, 100.540258 13.770253, 100.540000 13.770253, 100.540000 13.770000))'),
    ('6', 'P-214-3390', 'CM-15A', '410 Basin Pkwy', 'Village 3', '1002', '10', 'MX-2', 'active', '2890', 'Basin Civic Holdings', '2026-07-19',
     'POLYGON((100.550000 13.775000, 100.550497 13.775000, 100.550497 13.775486, 100.550000 13.775486, 100.550000 13.775000))'),
    ('7', 'P-227-9041', 'CM-15A', '17 Orchard Path', 'Village 1', '1002', '10', 'AG-1', 'active', '12400', 'Greenvale Growers Co-op', '2026-09-08',
     'POLYGON((100.560000 13.780000, 100.561030 13.780000, 100.561030 13.781007, 100.560000 13.781007, 100.560000 13.780000))'),
    ('8', 'P-259-0477', 'CM-18B', '12 Courthouse Sq', 'Village 2', '2001', '20', 'C-2', 'active', '1840', 'Municipal Archive Annex', '2026-12-01',
     'POLYGON((100.570000 14.285000, 100.570398 14.285000, 100.570398 14.285388, 100.570000 14.285388, 100.570000 14.285000))'),
    ('9', 'P-264-7810', 'CM-18B', '54 Franklin Ave', 'Village 3', '2001', '20', 'C-2', 'active', '1120', 'Vanguard Title & Escrow', '2026-10-17',
     'POLYGON((100.580000 14.290000, 100.580310 14.290000, 100.580310 14.290303, 100.580000 14.290303, 100.580000 14.290000))'),
    ('10', 'P-278-3902', 'CM-19A', '615 Depot St', 'Village 1', '2002', '20', 'IND-1', 'active', '5420', 'Westfield Rail Logistics', '2026-08-29',
     'POLYGON((100.590000 14.295000, 100.590682 14.295000, 100.590682 14.295666, 100.590000 14.295666, 100.590000 14.295000))');
