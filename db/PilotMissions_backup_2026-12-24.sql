--
-- PostgreSQL database dump
--

\restrict ifq5YeQihau4xbb4Poa61L6ieZ0JQBB52QP7aNSdyuQwqZPA9uzjjwsQV9z7lNh

-- Dumped from database version 18.7 (Debian 18.7-1.pgdg13+5)
-- Dumped by pg_dump version 18.7 (Debian 18.7-1.pgdg13+5)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: PilotMissions; Type: TABLE; Schema: public; Owner: admin
--

CREATE TABLE public."PilotMissions" (
    "Id" bigint NOT NULL,
    "Year" integer NOT NULL,
    "Month" integer NOT NULL,
    "dayFlyMinutes" integer NOT NULL,
    "NightFlyMinutes" integer NOT NULL,
    "pilotId" uuid NOT NULL,
    CONSTRAINT "PilotMissions_Month_check" CHECK ((("Month" >= 1) AND ("Month" <= 12))),
    CONSTRAINT "PilotMissions_NightFlyMinutes_check" CHECK (("NightFlyMinutes" >= 0)),
    CONSTRAINT "PilotMissions_dayFlyMinutes_check" CHECK (("dayFlyMinutes" >= 0))
);


ALTER TABLE public."PilotMissions" OWNER TO admin;

--
-- Name: PilotMissions_Id_seq; Type: SEQUENCE; Schema: public; Owner: admin
--

ALTER TABLE public."PilotMissions" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PilotMissions_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Data for Name: PilotMissions; Type: TABLE DATA; Schema: public; Owner: admin
--

COPY public."PilotMissions" ("Id", "Year", "Month", "dayFlyMinutes", "NightFlyMinutes", "pilotId") FROM stdin;
1	2024	1	2121	816	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
2	2024	2	2272	721	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
3	2024	3	1997	703	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
4	2024	4	2395	672	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
5	2024	5	2638	688	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
6	2024	6	2781	687	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
7	2024	7	2969	632	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
8	2024	8	2562	494	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
9	2024	9	2506	719	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
10	2024	10	2191	778	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
11	2024	11	2155	729	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
12	2024	12	2015	821	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
13	2025	1	2238	945	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
14	2025	2	2275	794	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
15	2025	3	2195	810	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
16	2025	4	2253	734	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
17	2025	5	2486	598	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
18	2025	6	2633	475	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
19	2025	7	2977	660	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
20	2025	8	2888	490	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
21	2025	9	2763	505	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
22	2025	10	2267	737	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
23	2025	11	2409	655	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
24	2025	12	1863	733	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
25	2026	1	1907	774	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
26	2026	2	1897	941	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
27	2026	3	2004	739	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
28	2026	4	2466	617	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
29	2026	5	2365	626	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
30	2026	6	2949	636	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
31	2026	7	2785	502	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
32	2026	8	2508	669	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
33	2026	9	2361	590	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
34	2026	10	2284	711	8c0e4db2-a9a2-44f6-8572-bb9df5e999e7
35	2024	1	1747	1152	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
36	2024	2	1442	1203	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
37	2024	3	1936	1256	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
38	2024	4	1824	1059	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
39	2024	5	2011	938	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
40	2024	6	2158	1009	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
41	2024	7	2475	985	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
42	2024	8	2278	994	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
43	2024	9	1981	1122	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
44	2024	10	1925	1137	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
45	2024	11	1548	1172	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
46	2024	12	1798	1127	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
47	2025	1	1270	1290	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
48	2025	2	1713	1293	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
49	2025	3	1738	1271	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
50	2025	4	2124	1012	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
51	2025	5	1951	936	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
52	2025	6	2147	911	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
53	2025	7	2119	980	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
54	2025	8	2289	936	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
55	2025	9	2302	1093	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
56	2025	10	2138	1211	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
57	2025	11	1888	1103	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
58	2025	12	1505	1354	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
59	2026	1	1682	1265	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
60	2026	2	1782	1250	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
61	2026	3	1778	1072	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
62	2026	4	2060	1093	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
63	2026	5	2101	1053	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
64	2026	6	2214	1052	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
65	2026	7	2055	1074	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
66	2026	8	2078	961	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
67	2026	9	2131	1060	965a5e42-61b9-4993-96dc-7a5e4b29b1ac
68	2024	1	2705	694	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
69	2024	2	2578	651	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
70	2024	3	2543	412	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
71	2024	4	2919	575	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
72	2024	5	3252	419	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
73	2024	6	3305	366	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
74	2024	7	3486	403	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
75	2024	8	3222	421	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
76	2024	9	3348	383	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
77	2024	10	2932	433	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
78	2024	11	2903	528	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
79	2024	12	2778	546	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
80	2025	1	2438	633	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
81	2025	2	2417	559	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
82	2025	3	2836	631	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
83	2025	4	2771	425	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
84	2025	5	2928	358	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
85	2025	6	3205	433	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
86	2025	7	3499	205	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
87	2025	8	3113	333	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
88	2025	9	3294	293	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
89	2025	10	2976	531	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
90	2025	11	2939	588	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
91	2025	12	2467	562	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
92	2026	1	2572	672	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
93	2026	2	2507	522	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
94	2026	3	2687	500	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
95	2026	4	2768	372	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
96	2026	5	3334	433	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
97	2026	6	3290	314	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
98	2026	7	3446	383	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
99	2026	8	3451	214	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
100	2026	9	2864	293	cd2fcb9e-1af1-4a6f-8f52-d68b0872edf7
\.


--
-- Name: PilotMissions_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: admin
--

SELECT pg_catalog.setval('public."PilotMissions_Id_seq"', 100, true);


--
-- Name: PilotMissions PilotMissions_pkey; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public."PilotMissions"
    ADD CONSTRAINT "PilotMissions_pkey" PRIMARY KEY ("Id");


--
-- Name: PilotMissions_pilotId_idx; Type: INDEX; Schema: public; Owner: admin
--

CREATE INDEX "PilotMissions_pilotId_idx" ON public."PilotMissions" USING btree ("pilotId");


--
-- Name: PilotMissions PilotMissions_pilotId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public."PilotMissions"
    ADD CONSTRAINT "PilotMissions_pilotId_fkey" FOREIGN KEY ("pilotId") REFERENCES public."Pilots"("Id");


--
-- PostgreSQL database dump complete
--

\unrestrict ifq5YeQihau4xbb4Poa61L6ieZ0JQBB52QP7aNSdyuQwqZPA9uzjjwsQV9z7lNh

